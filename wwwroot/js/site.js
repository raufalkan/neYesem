async function api(method, url, body) {
  const opts = {
    method,
    headers: { 'Content-Type': 'application/json' },
    credentials: 'include'
  };
  if (body) opts.body = JSON.stringify(body);
  const res = await fetch(url, opts);
  const data = await res.json().catch(() => ({}));
  return { ok: res.ok, status: res.status, data };
}

async function requireAuth() {
  const r = await api('GET', '/api/auth/check');
  if (!r.ok) {
    window.location.href = '/pages/login.html';
    return null;
  }
  return r.data;
}

async function logout() {
  await api('POST', '/api/auth/logout');
  window.location.href = '/pages/login.html';
}

function getCurrentMealType() {
  const h = new Date().getHours();
  if (h >= 6 && h < 11)  return 'breakfast';
  if (h >= 11 && h < 15) return 'lunch';
  if (h >= 15 && h < 18) return 'snack';
  if (h >= 18 && h < 23) return 'dinner';
  return 'snack';
}

function mealTypeLabel(type) {
  return { breakfast: 'Breakfast', lunch: 'Lunch', dinner: 'Dinner', snack: 'Snack' }[type] || type;
}

function mealTypeEmoji(type) {
  return { breakfast: '🌅', lunch: '☀️', dinner: '🌙', snack: '🍎' }[type] || '🍽️';
}

function showToast(msg, type = 'success') {
  const existing = document.getElementById('toast');
  if (existing) existing.remove();

  const toast = document.createElement('div');
  toast.id = 'toast';
  toast.textContent = msg;
  const colors = { success: '#10b981', error: '#ef4444', info: '#3b82f6' };
  toast.style.cssText = `
    position:fixed;bottom:24px;left:50%;transform:translateX(-50%);
    background:${colors[type]||colors.success};color:#fff;
    padding:12px 24px;border-radius:14px;font-size:14px;font-weight:600;
    z-index:9999;animation:fadeIn .2s ease;
    box-shadow:0 8px 24px rgba(0,0,0,.15);
    font-family:'Inter',system-ui,sans-serif;
  `;
  document.body.appendChild(toast);
  setTimeout(() => toast.remove(), 2800);
}

function getGreeting(name) {
  const h = new Date().getHours();
  if (h < 12) return `Good morning, ${name}!`;
  if (h < 18) return `Good afternoon, ${name}!`;
  return `Good evening, ${name}!`;
}

function getGreetingEmoji() {
  const h = new Date().getHours();
  if (h < 12) return '☀️';
  if (h < 18) return '👋';
  return '🌙';
}

function formatDate(d) {
  return new Date(d).toLocaleDateString('en-US', { day: 'numeric', month: 'long', year: 'numeric' });
}

function injectNavbar(activePage) {
  const nav = document.getElementById('navbar');
  if (!nav) return;
  nav.innerHTML = `
    <nav class="navbar navbar-expand-lg navbar-dark" style="background:rgba(26,26,46,.97)">
      <div class="container">
        <a class="navbar-brand fw-bold" href="/pages/index.html">🍽️ Ne Yesem</a>
        <button class="navbar-toggler border-0" type="button" data-bs-toggle="collapse" data-bs-target="#navMenu">
          <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse" id="navMenu">
          <ul class="navbar-nav me-auto gap-1">
            <li class="nav-item"><a class="nav-link ${activePage==='home'?'active':''}" href="/pages/index.html">Home</a></li>
            <li class="nav-item"><a class="nav-link ${activePage==='swipe'?'active':''}" href="/pages/swipe.html">What to Eat?</a></li>
            <li class="nav-item"><a class="nav-link ${activePage==='meallog'?'active':''}" href="/pages/meal-log.html">Daily Log</a></li>
            <li class="nav-item"><a class="nav-link ${activePage==='weekly'?'active':''}" href="/pages/weekly-plan.html">Weekly Plan</a></li>
            <li class="nav-item"><a class="nav-link ${activePage==='foods'?'active':''}" href="/pages/foods.html">Foods</a></li>
            <li class="nav-item"><a class="nav-link ${activePage==='favorites'?'active':''}" href="/pages/favorites.html">Favorites</a></li>
            <li class="nav-item"><a class="nav-link ${activePage==='profile'?'active':''}" href="/pages/profile.html">Profile</a></li>
          </ul>
          <button class="btn btn-outline-light btn-sm px-3" onclick="logout()">Logout</button>
        </div>
      </div>
    </nav>
  `;
}

function getFoodImage(name) {
  return null;
}

let waterReminderInterval = null;

function startWaterReminder(goalMl, currentMl) {
  if (waterReminderInterval) clearInterval(waterReminderInterval);
  if (currentMl >= goalMl) return;

  waterReminderInterval = setInterval(() => {
    showWaterReminder();
  }, 45 * 60 * 1000);

  if ('Notification' in window && Notification.permission === 'default') {
    Notification.requestPermission();
  }
}

function showWaterReminder() {
  const existing = document.querySelector('.water-reminder');
  if (existing) existing.remove();

  const div = document.createElement('div');
  div.className = 'water-reminder';
  div.innerHTML = `
    <span style="font-size:28px">💧</span>
    <div>
      <div style="font-weight:700;font-size:14px">Time to drink water!</div>
      <div style="font-size:12px;color:#64748b">Drink a glass of water, your body will thank you.</div>
    </div>
    <button onclick="this.parentElement.remove()" style="background:none;border:none;font-size:18px;cursor:pointer;color:#94a3b8;margin-left:auto">✕</button>
  `;
  document.body.appendChild(div);
  setTimeout(() => div.remove(), 10000);

  if ('Notification' in window && Notification.permission === 'granted') {
    new Notification('💧 Water Reminder', {
      body: "Don't forget to drink a glass of water!",
      icon: '💧'
    });
  }
}

function formatMl(ml) {
  if (ml >= 1000) return (ml / 1000).toFixed(1) + ' L';
  return ml + ' ml';
}
