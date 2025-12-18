<script setup>
import { ref, onMounted } from 'vue';

// Reactive state for the notes list and the new note text
const notes = ref([]);
const newNoteText = ref('');
const apiBaseUrl = 'https://localhost:7239'; // Adjust if your API runs elsewhere

// Fetch all notes from the API
async function fetchNotes() {
  try {
    const response = await fetch(`${apiBaseUrl}/api/notes`);
    if (!response.ok) {
      console.error('Failed to fetch notes', response.status);
      return;
    }

    // Parse JSON response into JavaScript array
    const data = await response.json();
    notes.value = data;
  } catch (error) {
    console.error('Error fetching notes:', error);
  }
}

// Send a new note to the API
async function addNote() {
  const text = newNoteText.value.trim();
  if (text === '') {
    // Simple client-side validation
    alert('Please enter a note.');
    return;
  }

  try {
    const response = await fetch(`${apiBaseUrl}/api/notes`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      // Convert JS object to JSON string
      body: JSON.stringify({ text }),
    });

    if (!response.ok) {
      console.error('Failed to add note', response.status);
      return;
    }

    // Option 1: Re-fetch all notes
    await fetchNotes();

    // Clear the input box
    newNoteText.value = '';
  } catch (error) {
    console.error('Error adding note:', error);
  }
}

// When the component is mounted, fetch existing notes
onMounted(() => {
  fetchNotes();
});
</script>

<template>
  <div class="app-container">
    <div class="notes-card">
      <div class="header">
        <h1 class="title">
          <span class="icon">📝</span>
          Notes
        </h1>
        <div class="subtitle">Capture your thoughts</div>
      </div>

      <div class="input-section">
        <div class="input-wrapper">
          <input
            v-model="newNoteText"
            type="text"
            placeholder="What's on your mind?"
            class="note-input"
            @keyup.enter="addNote"
          />
          <button @click="addNote" class="add-button">
            <span class="button-text">Add Note</span>
            <span class="button-icon">→</span>
          </button>
        </div>
      </div>

      <div class="notes-section">
        <div class="section-header">
          <h2 class="section-title">Your Notes</h2>
          <span class="note-count">{{ notes.length }}</span>
        </div>
        
        <div v-if="notes.length === 0" class="empty-state">
          <div class="empty-icon">✨</div>
          <p class="empty-text">No notes yet. Start by adding one above!</p>
        </div>
        
        <ul v-else class="notes-list">
          <li v-for="note in notes" :key="note.id" class="note-item">
            <div class="note-id">{{ note.id }}</div>
            <div class="note-text">{{ note.text }}</div>
          </li>
        </ul>
      </div>
    </div>
  </div>
</template>

<style scoped>
* {
  box-sizing: border-box;
}

.app-container {
  min-height: 100vh;
  background: linear-gradient(135deg, #8D9F87 0%, #6F9283 100%);
  padding: 0;
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
}

.notes-card {
  min-height: 100vh;
  width: 100%;
  background: rgba(255, 255, 255, 0.95);
  backdrop-filter: blur(10px);
  
  animation: slideUp 0.6s ease-out;
}

@keyframes slideUp {
  from {
    opacity: 0;
    transform: translateY(30px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.header {
  background: linear-gradient(135deg, #6F9283 0%, #8D9F87 100%);
  padding: 2.5rem 2rem;
  text-align: center;
  color: white;
}

.title {
  margin: 0;
  font-size: 2.5rem;
  font-weight: 700;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.75rem;
}

.icon {
  font-size: 2.5rem;
  animation: float 3s ease-in-out infinite;
}

@keyframes float {
  0%, 100% {
    transform: translateY(0px);
  }
  50% {
    transform: translateY(-10px);
  }
}

.subtitle {
  margin-top: 0.5rem;
  font-size: 1rem;
  opacity: 0.95;
  font-weight: 300;
  letter-spacing: 0.5px;
}

.input-section {
  padding: 2rem;
  background: white;
}

.input-wrapper {
  display: flex;
  gap: 1rem;
  flex-wrap: wrap;
}

.note-input {
  flex: 1;
  min-width: 250px;
  padding: 1rem 1.25rem;
  border: 2px solid #e0e0e0;
  border-radius: 12px;
  font-size: 1rem;
  transition: all 0.3s ease;
  outline: none;
}

.note-input:focus {
  border-color: #6F9283;
  box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
  transform: translateY(-2px);
}

.note-input::placeholder {
  color: #999;
}

.add-button {
  padding: 1rem 2rem;
  background: linear-gradient(135deg, #6F9283 0%, #8D9F87 100%);
  color: white;
  border: none;
  border-radius: 12px;
  font-size: 1rem;
  font-weight: 600;
  cursor: pointer;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  transition: all 0.3s ease;
  box-shadow: 0 4px 15px #6F9283;
}

.add-button:hover {
  transform: translateY(-2px);
  box-shadow: 0 6px 20px #6F9283;
}

.add-button:active {
  transform: translateY(0);
}

.button-icon {
  font-size: 1.25rem;
  transition: transform 0.3s ease;
}

.add-button:hover .button-icon {
  transform: translateX(4px);
}

.notes-section {
  padding: 2rem;
  background: #f8f9fa;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1.5rem;
}

.section-title {
  margin: 0;
  font-size: 1.5rem;
  color: #333;
  font-weight: 600;
}

.note-count {
  background: linear-gradient(135deg, #6F9283 0%, #8D9F87 100%);
  color: white;
  padding: 0.25rem 0.75rem;
  border-radius: 20px;
  font-size: 0.875rem;
  font-weight: 600;
}

.empty-state {
  text-align: center;
  padding: 3rem 2rem;
}

.empty-icon {
  font-size: 4rem;
  margin-bottom: 1rem;
  animation: pulse 2s ease-in-out infinite;
}

@keyframes pulse {
  0%, 100% {
    opacity: 1;
    transform: scale(1);
  }
  50% {
    opacity: 0.7;
    transform: scale(1.1);
  }
}

.empty-text {
  color: #666;
  font-size: 1rem;
  margin: 0;
}

.notes-list {
  list-style: none;
  padding: 0;
  margin: 0;
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.note-item {
  background: white;
  padding: 1.25rem;
  border-radius: 12px;
  display: flex;
  gap: 1rem;
  align-items: flex-start;
  transition: all 0.3s ease;
  border: 2px solid transparent;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.05);
  animation: fadeIn 0.4s ease-out;
}

@keyframes fadeIn {
  from {
    opacity: 0;
    transform: translateX(-20px);
  }
  to {
    opacity: 1;
    transform: translateX(0);
  }
}

.note-item:hover {
  transform: translateX(4px);
  border-color: #667eea;
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.15);
}

.note-id {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  min-width: 32px;
  height: 32px;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 600;
  font-size: 0.875rem;
  flex-shrink: 0;
}

.note-text {
  flex: 1;
  color: #333;
  line-height: 1.6;
  font-size: 1rem;
  word-break: break-word;
}

@media (max-width: 640px) {
  .header {
    padding: 2rem 1.5rem;
  }

  .title {
    font-size: 2rem;
  }

  .input-section {
    padding: 1.5rem;
  }

  .input-wrapper {
    flex-direction: column;
  }

  .note-input,
  .add-button {
    width: 100%;
  }

  .notes-section {
    padding: 1.5rem;
  }
}
</style>