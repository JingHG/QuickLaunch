
const fs = require('fs');
const path = require('path');

// 1. Language definitions and meta
const languages = {
  "zh-CN": { name: "🇨🇳 简体中文 (Simplified Chinese)", title: "QuickLaunch Win11 - 官方帮助文档与使用指南", subtitle: "Windows 11 现代化桌面超级工具栏与极速启动器", search: "搜索功能、热键或操作...", chTitle: "章节导航", copy: "© 2026 QuickLaunch Win11 团队. 保留所有权利." },
  "zh-TW": { name: "🇭🇰 繁體中文 (Traditional Chinese)", title: "QuickLaunch Win11 - 官方說明文件與使用指南", subtitle: "Windows 11 現代化桌面超級工具列與極速啟動器", search: "搜尋功能、快速鍵或操作...", chTitle: "章節目錄", copy: "© 2026 QuickLaunch Win11 團隊. 保留所有權利." },
  "en": { name: "🇺🇸 English (US)", title: "QuickLaunch Win11 - Official Documentation & User Guide", subtitle: "Modern Desktop Super Toolbar & High-speed Launcher for Windows 11", search: "Search features, hotkeys, actions...", chTitle: "Navigation", copy: "© 2026 QuickLaunch Win11 Team. All rights reserved." },
  "ja": { name: "🇯🇵 日本語 (Japanese)", title: "QuickLaunch Win11 - 公式ヘルプドキュメントとユーザーガイド", subtitle: "Windows 11 向けモダンデスクトップツールバー＆高速ランチャー", search: "機能、ショートカットを検索...", chTitle: "目次ナビゲーション", copy: "© 2026 QuickLaunch Win11 Team. All rights reserved." },
  "ko": { name: "🇰🇷 한국어 (Korean)", title: "QuickLaunch Win11 - 공식 도움말 문서 및 사용자 가이드", subtitle: "Windows 11용 모던 데스크톱 슈퍼 툴바 및 빠른 실행기", search: "기능, 단축키, 작업 검색...", chTitle: "목차 탐색", copy: "© 2026 QuickLaunch Win11 Team. All rights reserved." },
  "es": { name: "🇪🇸 Español (Spanish)", title: "QuickLaunch Win11 - Documentación Oficial y Guía del Usuario", subtitle: "Barra de herramientas de escritorio moderna y lanzador rápido para Windows 11", search: "Buscar funciones, atajos...", chTitle: "Navegación", copy: "© 2026 QuickLaunch Win11 Team. Todos los derechos reservados." },
  "fr": { name: "🇫🇷 Français (French)", title: "QuickLaunch Win11 - Documentation Officielle & Guide Utilisateur", subtitle: "Barre d'outils de bureau moderne et lanceur rapide pour Windows 11", search: "Rechercher des fonctionnalités, raccourcis...", chTitle: "Navigation", copy: "© 2026 QuickLaunch Win11 Team. Tous droits réservés." },
  "ru": { name: "🇷🇺 Русский (Russian)", title: "QuickLaunch Win11 - Руководство пользователя и документация", subtitle: "Современная панель инструментов и быстрый запуск для Windows 11", search: "Поиск функций, клавиш...", chTitle: "Навигация", copy: "© 2026 QuickLaunch Win11 Team. Все права защищены." },
  "pt": { name: "🇵🇹 Português (Portuguese)", title: "QuickLaunch Win11 - Documentação Oficial e Guia do Usuário", subtitle: "Barra de ferramentas moderna e inicializador rápido para Windows 11", search: "Pesquisar recursos, atalhos...", chTitle: "Navegação", copy: "© 2026 QuickLaunch Win11 Team. Todos os direitos reservados." },
  "de": { name: "🇩🇪 Deutsch (German)", title: "QuickLaunch Win11 - Offizielle Dokumentation & Benutzerhandbuch", subtitle: "Moderne Desktop-Symbolleiste und Schnellstarter für Windows 11", search: "Funktionen, Tasten suchen...", chTitle: "Inhaltsverzeichnis", copy: "© 2026 QuickLaunch Win11 Team. Alle Rechte vorbehalten." }
};

console.log("Languages defined:", Object.keys(languages).length);
