const form = document.querySelector('#task-form');
const titleInput = document.querySelector('#task-title');
const taskList = document.querySelector('#task-list');
const emptyState = document.querySelector('#empty-state');
const taskCount = document.querySelector('#task-count');
const formError = document.querySelector('#form-error');

async function loadTasks() {
  const response = await fetch('/api/tasks');
  if (!response.ok) throw new Error('Unable to load tasks.');
  renderTasks(await response.json());
}

function renderTasks(tasks) {
  taskList.replaceChildren();
  emptyState.hidden = tasks.length > 0;
  const remaining = tasks.filter(task => !task.completed).length;
  taskCount.textContent = `${remaining} ${remaining === 1 ? 'task' : 'tasks'} left`;

  for (const task of tasks) {
    const item = document.createElement('li');
    item.className = `task-item${task.completed ? ' completed' : ''}`;

    const completeButton = document.createElement('button');
    completeButton.className = 'complete-button';
    completeButton.type = 'button';
    completeButton.title = task.completed ? 'Mark as incomplete' : 'Mark as complete';
    completeButton.setAttribute('aria-label', completeButton.title);
    completeButton.textContent = task.completed ? '?' : '';
    completeButton.addEventListener('click', () => updateTask(task.id));

    const title = document.createElement('span');
    title.className = 'task-title';
    title.textContent = task.title;

    const deleteButton = document.createElement('button');
    deleteButton.className = 'delete-button';
    deleteButton.type = 'button';
    deleteButton.title = 'Delete task';
    deleteButton.setAttribute('aria-label', `Delete ${task.title}`);
    deleteButton.textContent = '×';
    deleteButton.addEventListener('click', () => deleteTask(task.id));

    item.append(completeButton, title, deleteButton);
    taskList.append(item);
  }
}

form.addEventListener('submit', async event => {
  event.preventDefault();
  formError.hidden = true;
  const title = titleInput.value.trim();
  if (!title) return;

  const response = await fetch('/api/tasks', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ title })
  });

  if (!response.ok) {
    formError.textContent = 'Please enter a valid task title.';
    formError.hidden = false;
    return;
  }

  titleInput.value = '';
  titleInput.focus();
  await loadTasks();
});

async function updateTask(id) {
  const response = await fetch(`/api/tasks/${id}/complete`, { method: 'PUT' });
  if (response.ok) await loadTasks();
}

async function deleteTask(id) {
  const response = await fetch(`/api/tasks/${id}`, { method: 'DELETE' });
  if (response.ok) await loadTasks();
}

loadTasks().catch(() => {
  formError.textContent = 'Unable to connect to the task manager.';
  formError.hidden = false;
});
