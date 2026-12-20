
const fs = require('fs');
const path = require('path');

// Read docData from generate_help_html.js by evaluating the object part
const docData = require('./docData.json');
console.log("Loaded docData with languages:", Object.keys(docData).length);

const htmlHead = `<!DOCTYPE html>
<html lang="zh-CN" data-theme="dark">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title id="docTitle">QuickLaunch Win11 - 用户帮助文档与使用指南</title>
    <style>
        :root {
            --bg-color: #0f172a;
            --card-bg: rgba(30, 41, 59, 0.75);
            --card-hover: rgba(51, 65, 85, 0.85);
            --sidebar-bg: #1e293b;
            --text-primary: #f8fafc;
            --text-secondary: #94a3b8;
            --accent: #3b82f6;
            --accent-hover: #2563eb;
            --border-color: rgba(255, 255, 255, 0.1);
            --code-bg: #090d16;
            --tag-bg: rgba(59, 130, 246, 0.18);
            --badge-bg: #1d4ed8;
            --shadow: 0 10px 25px -5px rgba(0, 0, 0, 0.3), 0 8px 10px -6px rgba(0, 0, 0, 0.3);
        }
        [data-theme="light"] {
            --bg-color: #f1f5f9;
            --card-bg: rgba(255, 255, 255, 0.88);
            --card-hover: rgba(248, 250, 252, 0.98);
            --sidebar-bg: #ffffff;
            --text-primary: #0f172a;
            --text-secondary: #475569;
            --accent: #2563eb;
            --accent-hover: #1d4ed8;
            --border-color: rgba(0, 0, 0, 0.1);
            --code-bg: #e2e8f0;
            --tag-bg: rgba(37, 99, 235, 0.12);
            --badge-bg: #2563eb;
            --shadow: 0 10px 25px -5px rgba(0, 0, 0, 0.08), 0 8px 10px -6px rgba(0, 0, 0, 0.04);
        }
        * { box-sizing: border-box; margin: 0; padding: 0; }
        html { scroll-behavior: smooth; }
        body {
            font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif;
            background-color: var(--bg-color);
            color: var(--text-primary);
            line-height: 1.65;
            display: flex;
            min-height: 100vh;
            transition: background-color 0.25s ease, color 0.25s ease;
        }

        /* Sidebar Navigation */
        .sidebar {
            width: 320px;
            background-color: var(--sidebar-bg);
            border-right: 1px solid var(--border-color);
            padding: 24px 18px;
            position: fixed;
            top: 0;
            bottom: 0;
            left: 0;
            overflow-y: auto;
            z-index: 100;
            display: flex;
            flex-direction: column;
            backdrop-filter: blur(20px);
            box-shadow: var(--shadow);
            transition: background-color 0.25s ease;
        }
        .brand {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 20px;
            padding-bottom: 16px;
            border-bottom: 1px solid var(--border-color);
        }
        .brand .logo {
            font-size: 28px;
            line-height: 1;
        }
        .brand-text h1 {
            font-size: 18px;
            font-weight: 700;
            letter-spacing: -0.3px;
        }
        .brand-text .badge {
            display: inline-block;
            font-size: 11px;
            font-weight: 600;
            background-color: var(--badge-bg);
            color: #fff;
            padding: 2px 8px;
            border-radius: 999px;
            margin-top: 3px;
        }

        /* Search input in sidebar */
        .search-box {
            margin-bottom: 20px;
            position: relative;
        }
        .search-input {
            width: 100%;
            padding: 9px 12px 9px 34px;
            border-radius: 8px;
            border: 1px solid var(--border-color);
            background: var(--code-bg);
            color: var(--text-primary);
            font-size: 13px;
            outline: none;
            transition: border-color 0.2s ease, box-shadow 0.2s ease;
        }
        .search-input:focus {
            border-color: var(--accent);
            box-shadow: 0 0 0 2px rgba(59, 130, 246, 0.25);
        }
        .search-icon {
            position: absolute;
            left: 11px;
            top: 50%;
            transform: translateY(-50%);
            font-size: 14px;
            color: var(--text-secondary);
            pointer-events: none;
        }

        /* Nav Links */
        .nav-title {
            font-size: 12px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.8px;
            color: var(--text-secondary);
            margin-bottom: 10px;
            padding-left: 6px;
        }
        .nav-links {
            list-style: none;
            display: flex;
            flex-direction: column;
            gap: 4px;
            flex: 1;
        }
        .nav-link {
            display: flex;
            align-items: center;
            gap: 10px;
            padding: 10px 12px;
            border-radius: 8px;
            color: var(--text-secondary);
            text-decoration: none;
            font-size: 14px;
            font-weight: 500;
            transition: all 0.18s ease;
        }
        .nav-link:hover {
            color: var(--text-primary);
            background-color: var(--tag-bg);
        }
        .nav-link.active {
            color: #fff;
            background-color: var(--accent);
            font-weight: 600;
        }

        /* Main Content */
        .main-content {
            margin-left: 320px;
            flex: 1;
            padding: 36px 48px 60px;
            max-width: 1100px;
        }

        /* Top Bar */
        .top-bar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 32px;
            padding-bottom: 16px;
            border-bottom: 1px solid var(--border-color);
            gap: 16px;
            flex-wrap: wrap;
        }
        .top-bar .subtitle {
            font-size: 14px;
            color: var(--text-secondary);
            font-weight: 500;
        }
        .top-controls {
            display: flex;
            align-items: center;
            gap: 12px;
        }
        .lang-select {
            padding: 8px 14px;
            border-radius: 8px;
            background-color: var(--card-bg);
            color: var(--text-primary);
            border: 1px solid var(--border-color);
            font-size: 13px;
            font-weight: 600;
            cursor: pointer;
            outline: none;
            transition: border-color 0.2s ease;
        }
        .lang-select:hover, .lang-select:focus {
            border-color: var(--accent);
        }
        .theme-btn {
            background-color: var(--card-bg);
            border: 1px solid var(--border-color);
            color: var(--text-primary);
            padding: 8px 12px;
            border-radius: 8px;
            cursor: pointer;
            font-size: 15px;
            display: flex;
            align-items: center;
            justify-content: center;
            transition: background-color 0.2s, border-color 0.2s;
        }
        .theme-btn:hover {
            border-color: var(--accent);
            background-color: var(--tag-bg);
        }

        /* Section & Cards */
        section {
            margin-bottom: 48px;
            scroll-margin-top: 24px;
        }
        .section-header {
            margin-bottom: 20px;
        }
        .section-header h2 {
            font-size: 24px;
            font-weight: 700;
            color: var(--text-primary);
            display: flex;
            align-items: center;
            gap: 10px;
        }
        .section-header p {
            color: var(--text-secondary);
            font-size: 14px;
            margin-top: 4px;
        }

        .card {
            background-color: var(--card-bg);
            border: 1px solid var(--border-color);
            border-radius: 12px;
            padding: 22px 24px;
            margin-bottom: 16px;
            box-shadow: var(--shadow);
            backdrop-filter: blur(12px);
            transition: transform 0.18s ease, box-shadow 0.18s ease, border-color 0.18s ease;
        }
        .card:hover {
            border-color: var(--accent);
        }

        .grid-2 {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
            gap: 16px;
            margin-top: 16px;
        }
        .feature-box {
            background: var(--card-bg);
            border: 1px solid var(--border-color);
            border-radius: 10px;
            padding: 18px 20px;
            transition: transform 0.2s ease, border-color 0.2s ease;
        }
        .feature-box:hover {
            border-color: var(--accent);
            transform: translateY(-2px);
        }
        .feature-box .icon {
            font-size: 24px;
            margin-bottom: 8px;
        }
        .feature-box h4 {
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 6px;
            color: var(--text-primary);
        }
        .feature-box p {
            font-size: 13px;
            color: var(--text-secondary);
            line-height: 1.55;
        }

        /* Step / List Items */
        .item-row {
            display: flex;
            gap: 14px;
            align-items: flex-start;
            padding: 12px 0;
            border-bottom: 1px solid var(--border-color);
        }
        .item-row:last-child { border-bottom: none; }
        .item-badge {
            display: inline-block;
            background: var(--tag-bg);
            color: var(--accent);
            font-weight: 700;
            font-size: 11px;
            padding: 4px 10px;
            border-radius: 6px;
            min-width: 60px;
            text-align: center;
            flex-shrink: 0;
        }
        .item-body h4 {
            font-size: 15px;
            font-weight: 600;
            margin-bottom: 3px;
        }
        .item-body p {
            font-size: 13px;
            color: var(--text-secondary);
        }

        /* Table */
        .table-wrap {
            overflow-x: auto;
            margin-top: 12px;
            border-radius: 8px;
            border: 1px solid var(--border-color);
        }
        table {
            width: 100%;
            border-collapse: collapse;
            text-align: left;
            font-size: 13px;
        }
        th, td {
            padding: 12px 16px;
            border-bottom: 1px solid var(--border-color);
        }
        th {
            background-color: var(--tag-bg);
            color: var(--text-primary);
            font-weight: 600;
        }
        tr:last-child td { border-bottom: none; }
        tr:hover td { background-color: var(--tag-bg); }
        .kbd {
            display: inline-block;
            background-color: var(--code-bg);
            border: 1px solid var(--border-color);
            padding: 3px 8px;
            border-radius: 5px;
            font-family: monospace;
            font-weight: 600;
            font-size: 12px;
            color: var(--accent);
        }

        /* Footer */
        footer {
            margin-top: 60px;
            padding-top: 20px;
            border-top: 1px solid var(--border-color);
            text-align: center;
            font-size: 13px;
            color: var(--text-secondary);
        }

        /* Responsive */
        @media (max-width: 860px) {
            body { flex-direction: column; }
            .sidebar {
                width: 100%;
                position: relative;
                border-right: none;
                border-bottom: 1px solid var(--border-color);
            }
            .main-content { margin-left: 0; padding: 20px; }
        }
    </style>
</head>
<body>
    <!-- Sidebar -->
    <aside class="sidebar">
        <div class="brand">
            <span class="logo">🚀</span>
            <div class="brand-text">
                <h1 id="brandName">QuickLaunch Win11</h1>
                <span class="badge" id="brandBadge">v2.0 官方文档</span>
            </div>
        </div>

        <div class="search-box">
            <span class="search-icon">🔍</span>
            <input type="text" id="searchInput" class="search-input" placeholder="搜索功能、热键、操作..." oninput="onSearch(this.value)" />
        </div>

        <div class="nav-title" id="navTitle">快速导航</div>
        <ul class="nav-links" id="navLinks"></ul>
    </aside>

    <!-- Main Content -->
    <main class="main-content">
        <!-- Top Bar -->
        <div class="top-bar">
            <div class="subtitle" id="topSubtitle">Windows 11 现代化桌面超级工具栏与极速启动器</div>
            <div class="top-controls">
                <select id="langSelect" class="lang-select" onchange="onLanguageChange(this.value)">
                    <option value="zh-CN">🇨🇳 简体中文 (Simplified Chinese)</option>
                    <option value="zh-TW">🇭🇰 繁體中文 (Traditional Chinese)</option>
                    <option value="en">🇺🇸 English (US)</option>
                    <option value="ja">🇯🇵 日本語 (Japanese)</option>
                    <option value="ko">🇰🇷 한국어 (Korean)</option>
                    <option value="es">🇪🇸 Español (Spanish)</option>
                    <option value="fr">🇫🇷 Français (French)</option>
                    <option value="ru">🇷🇺 Русский (Russian)</option>
                    <option value="pt">🇵🇹 Português (Portuguese)</option>
                    <option value="de">🇩🇪 Deutsch (German)</option>
                </select>
                <button class="theme-btn" id="themeBtn" onclick="toggleTheme()" title="切换深浅主题">🌓</button>
            </div>
        </div>

        <!-- Rendered Sections Container -->
        <div id="sectionsContainer"></div>

        <footer id="footerText">
            © 2026 QuickLaunch Win11 项目组. 兼容经典版本配置与备份. 原生 64 位高性能构建.
        </footer>
    </main>

    <script>
        const docData = ` + JSON.stringify(docData) + `;

        let currentLang = 'zh-CN';

        function detectInitialLanguage() {
            try {
                const saved = localStorage.getItem('quicklaunch_help_lang');
                if (saved && docData[saved]) return saved;
            } catch (e) {}

            const navLang = (navigator.language || navigator.userLanguage || '').toLowerCase();
            if (navLang.startsWith('zh-tw') || navLang.startsWith('zh-hk')) return 'zh-TW';
            if (navLang.startsWith('zh')) return 'zh-CN';
            if (navLang.startsWith('ja')) return 'ja';
            if (navLang.startsWith('ko')) return 'ko';
            if (navLang.startsWith('es')) return 'es';
            if (navLang.startsWith('fr')) return 'fr';
            if (navLang.startsWith('ru')) return 'ru';
            if (navLang.startsWith('pt')) return 'pt';
            if (navLang.startsWith('de')) return 'de';
            return 'en';
        }

        function renderPage(lang) {
            currentLang = lang;
            const data = docData[lang] || docData['en'];

            document.title = data.meta.pageTitle;
            document.getElementById('docTitle').innerText = data.meta.pageTitle;
            document.getElementById('brandName').innerText = data.meta.brand;
            document.getElementById('brandBadge').innerText = data.meta.badge;
            document.getElementById('topSubtitle').innerText = data.meta.subtitle;
            document.getElementById('navTitle').innerText = data.meta.navTitle;
            document.getElementById('searchInput').placeholder = data.meta.searchPlaceholder;
            document.getElementById('footerText').innerText = data.meta.footer;
            document.getElementById('langSelect').value = lang;

            const navEl = document.getElementById('navLinks');
            navEl.innerHTML = data.nav.map(function(n) {
                return '<li><a href="#' + n.id + '" class="nav-link" id="nav-' + n.id + '" data-nav="' + n.id + '"><span>' + n.icon + '</span><span>' + n.title + '</span></a></li>';
            }).join('');
            navEl.onclick = function(e) {
                var a = e.target.closest ? e.target.closest('a') : null;
                if (a && a.getAttribute('data-nav')) onNavClick(a.getAttribute('data-nav'));
            };

            const container = document.getElementById('sectionsContainer');
            const sec = data.sections;
            let html = '';

            const thLabels = {
                'zh-CN': { act: '操作名称', desc: '功能与运行说明', hk: '快捷键 / 手势', fn: '功能描述' },
                'zh-TW': { act: '操作名稱', desc: '功能與執行說明', hk: '快速鍵 / 手勢', fn: '功能描述' },
                'ja': { act: '操作名', desc: '機能と実行説明', hk: 'ショートカット / 操作', fn: '機能説明' },
                'ko': { act: '작업 이름', desc: '기능 및 실행 설명', hk: '단축키 / 제스처', fn: '기능 설명' },
                'es': { act: 'Nombre de Acción', desc: 'Descripción de función', hk: 'Atajo de teclado', fn: 'Descripción' },
                'fr': { act: "Nom de l'action", desc: 'Description de la fonction', hk: 'Raccourci clavier', fn: 'Description' },
                'ru': { act: 'Название действия', desc: 'Описание функции', hk: 'Горячая клавиша', fn: 'Описание' },
                'pt': { act: 'Nome da Ação', desc: 'Descrição da função', hk: 'Atalho de teclado', fn: 'Descrição' },
                'de': { act: 'Aktionsname', desc: 'Funktionsbeschreibung', hk: 'Tastenkürzel', fn: 'Beschreibung' },
                'en': { act: 'Action Name', desc: 'Description', hk: 'Hotkey / Gesture', fn: 'Function Description' }
            };
            const th = thLabels[lang] || thLabels['en'];


            // Section 1: Intro
            html += '<section id="intro">';
            html += '<div class="section-header"><h2>🚀 ' + sec.intro.title + '</h2><p>' + sec.intro.subtitle + '</p></div>';
            html += '<div class="card"><p style="font-size: 15px; margin-bottom: 12px;">' + sec.intro.desc + '</p>';
            html += '<div class="grid-2">';
            sec.intro.cards.forEach(function(c) {
                html += '<div class="feature-box"><div class="icon">' + c.icon + '</div><h4>' + c.title + '</h4><p>' + c.desc + '</p></div>';
            });
            html += '</div></div></section>';

            // Section 2: Gestures
            html += '<section id="gestures">';
            html += '<div class="section-header"><h2>🖱️ ' + sec.gestures.title + '</h2><p>' + sec.gestures.subtitle + '</p></div>';
            html += '<div class="card">';
            sec.gestures.items.forEach(function(it) {
                html += '<div class="item-row"><span class="item-badge">' + it.badge + '</span><div class="item-body"><h4>' + it.title + '</h4><p>' + it.desc + '</p></div></div>';
            });
            html += '</div></section>';

            // Section 3: Inhibit & Safety
            html += '<section id="inhibit">';
            html += '<div class="section-header"><h2>🛡️ ' + sec.inhibit.title + '</h2><p>' + sec.inhibit.subtitle + '</p></div>';
            html += '<div class="card">';
            sec.inhibit.items.forEach(function(it) {
                html += '<div class="item-row"><span class="item-badge">' + it.badge + '</span><div class="item-body"><h4>' + it.title + '</h4><p>' + it.desc + '</p></div></div>';
            });
            html += '</div></section>';

            // Section 4: Preferences (8 Tabs)
            html += '<section id="prefs">';
            html += '<div class="section-header"><h2>⚙️ ' + sec.prefs.title + '</h2><p>' + sec.prefs.subtitle + '</p></div>';
            html += '<div class="card"><div class="grid-2">';
            sec.prefs.tabs.forEach(function(tb) {
                html += '<div class="feature-box"><div class="icon">🏷️</div><h4>' + tb.name + '</h4><p>' + tb.desc + '</p></div>';
            });
            html += '</div></div></section>';

            // Section 5: i18n & Pure English Backup
            html += '<section id="i18n">';
            html += '<div class="section-header"><h2>🌐 ' + sec.i18n.title + '</h2><p>' + sec.i18n.subtitle + '</p></div>';
            html += '<div class="card"><p style="font-size: 14px; margin-bottom: 14px;">' + sec.i18n.desc + '</p>';
            sec.i18n.rules.forEach(function(r) {
                html += '<div class="item-row"><span class="item-badge" style="min-width: 70px;">i18n</span><div class="item-body"><h4>' + r.title + '</h4><p>' + r.desc + '</p></div></div>';
            });
            html += '</div></section>';

            // Section 6: 11 System Actions
            html += '<section id="actions">';
            html += '<div class="section-header"><h2>⚡ ' + sec.actions.title + '</h2><p>' + sec.actions.subtitle + '</p></div>';
            html += '<div class="card"><div class="table-wrap"><table><thead><tr><th style="width: 50px;">#</th><th style="width: 240px;">' + th.act + '</th><th>' + th.desc + '</th></tr></thead><tbody>';
            sec.actions.table.forEach(function(row) {
                html += '<tr><td><span class="kbd">' + row.id + '</span></td><td><strong>' + row.name + '</strong></td><td style="color: var(--text-secondary);">' + row.desc + '</td></tr>';
            });
            html += '</tbody></table></div></div></section>';

            // Section 7: FAQ & Hotkeys
            html += '<section id="faq">';
            html += '<div class="section-header"><h2>❓ ' + sec.faq.title + '</h2><p>' + sec.faq.subtitle + '</p></div>';
            html += '<div class="card" style="margin-bottom: 16px;"><div class="table-wrap"><table><thead><tr><th style="width: 180px;">' + th.hk + '</th><th>' + th.fn + '</th></tr></thead><tbody>';
            sec.faq.hotkeys.forEach(function(h) {
                html += '<tr><td><span class="kbd">' + h.key + '</span></td><td>' + h.desc + '</td></tr>';
            });
            html += '</tbody></table></div></div>';
            html += '<div class="card">';
            sec.faq.faqs.forEach(function(f) {
                html += '<div style="margin-bottom: 16px;"><h4 style="color: var(--accent); margin-bottom: 4px;">' + f.q + '</h4><p style="color: var(--text-secondary); font-size: 13px;">' + f.a + '</p></div>';
            });
            html += '</div></section>';

            container.innerHTML = html;
            updateActiveNav();
        }

        function onLanguageChange(lang) {
            try { localStorage.setItem('quicklaunch_help_lang', lang); } catch (e) {}
            renderPage(lang);
        }

        function toggleTheme() {
            const current = document.documentElement.getAttribute('data-theme') || 'dark';
            const next = current === 'dark' ? 'light' : 'dark';
            document.documentElement.setAttribute('data-theme', next);
            try { localStorage.setItem('quicklaunch_help_theme', next); } catch (e) {}
        }

        function onSearch(query) {
            const q = query.trim().toLowerCase();
            const sections = document.querySelectorAll('#sectionsContainer section');
            sections.forEach(function(sec) {
                if (!q) {
                    sec.style.display = '';
                    return;
                }
                const text = sec.innerText.toLowerCase();
                sec.style.display = text.includes(q) ? '' : 'none';
            });
        }

        function onNavClick(id) {
            document.querySelectorAll('.nav-link').forEach(function(a) { a.classList.remove('active'); });
            const target = document.getElementById('nav-' + id);
            if (target) target.classList.add('active');
        }

        function updateActiveNav() {
            const sections = document.querySelectorAll('#sectionsContainer section');
            let current = '';
            sections.forEach(function(sec) {
                const top = sec.getBoundingClientRect().top;
                if (top <= 140) current = sec.id;
            });
            if (current) {
                document.querySelectorAll('.nav-link').forEach(function(a) { a.classList.remove('active'); });
                const activeEl = document.getElementById('nav-' + current);
                if (activeEl) activeEl.classList.add('active');
            }
        }

        window.addEventListener('scroll', updateActiveNav);

        document.addEventListener('DOMContentLoaded', function() {
            try {
                const savedTheme = localStorage.getItem('quicklaunch_help_theme');
                if (savedTheme) document.documentElement.setAttribute('data-theme', savedTheme);
            } catch (e) {}
            const initialLang = detectInitialLanguage();
            renderPage(initialLang);
        });
    </script>
</body>
</html>`;

const targetPaths = [
  path.join(__dirname, "Help.html"),
  path.join("D:/Application/QuickLaunch", "Help.html")
];

for (const tp of targetPaths) {
  fs.writeFileSync(tp, htmlHead, 'utf8');
  console.log("Successfully written Help.html to:", tp, "Size:", htmlHead.length, "bytes");
}
