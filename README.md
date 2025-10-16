# Test Task – Unity Gameplay Prototype

## Overview
This small Unity project demonstrates a basic 2D gameplay prototype with UI flow. The level is created and visualized using **Tilemap**. It was created as part of a test assignment to showcase Unity development skills.

---

## Features

### Gameplay
- Player can move left and right using **horizontal input**.
- Player can **jump** when grounded.
- Player collects items (coins) which disappear when collected.
- **Sound effect** plays when a coin is collected.
- Score counter updates in **TextMeshPro** UI.
- Sprite flips based on movement direction.
- Rigidbody2D used for physics, velocity applied for movement.
- Ground check implemented using **Raycast** for reliable jumping.

### UI
- **Start menu** with "Play" and "Quit" buttons.
- **DOTween** used for **fade-in animation** of menu UI.
- CanvasGroup controls the alpha of the menu.

### Graphics
- Level designed with **Tilemap**.
- Simple 2D sprites used for player, coins, and background.
- Graphics are **placeholder assets**, demonstrating gameplay mechanics.

### Scripts
- `PlayerMovement.cs` – handles horizontal movement, jump, sprite flipping, animation parameters.
- `ScoreUI.cs` – updates and displays the score on the UI.
- `Coins.cs` – collectible items, update score and play sound when picked up.
- `MenuButtons.cs` – handles menu button clicks and scene transitions.
- `StartMenuFadeIn.cs` – uses DOTween to fade in the start menu.

---

## Notes
- Physics Material with **zero friction** applied to player and colliders.
- Rigidbody2D settings: Continuous collision detection, Interpolate enabled.
- Scripts structured to separate input, physics, and UI updates.
- ReadMe explains unique feature (DOTween fade-in) and implementation.

---

# Українська версія

## Огляд
Цей невеликий Unity проект демонструє базовий 2D прототип геймплею з UI. Рівень створений і відображений через **Tilemap**. Створено як частину тестового завдання для демонстрації навичок розробки на Unity.

---

## Особливості

### Геймплей
- Гравець може рухатися **вліво та вправо** за допомогою горизонтального вводу.
- Гравець може **стрибати**, якщо знаходиться на землі.
- Гравець збирає предмети (монети), які зникають при підборі.
- Після підбору монети відтворюється **звук**.
- Лічильник рахунку оновлюється у **TextMeshPro** UI.
- Спрайт обертається в залежності від напрямку руху.
- Для фізики використовується **Rigidbody2D**, рух через velocity.
- Перевірка землі через **Raycast** для коректного стрибка.

### UI
- **Стартове меню** з кнопками "Play" та "Quit".
- **DOTween** використаний для **fade-in анімації** меню.
- CanvasGroup керує прозорістю меню.

### Графіка
- Рівень створено через **Tilemap**.
- Використані прості 2D спрайти для гравця, монет і фону.
- Графіка є **placeholder assets**, для демонстрації геймплею.

### Скрипти
- `PlayerMovement.cs` – обробляє горизонтальний рух, стрибок, перевертання спрайта та параметри анімації.
- `ScoreUI.cs` – оновлює і показує рахунок на UI.
- `Coins.cs` – збирані предмети, оновлює рахунок і відтворює звук при підборі.
- `MenuButtons.cs` – обробляє натискання кнопок меню і перехід між сценами.
- `StartMenuFadeIn.cs` – використовує DOTween для плавного появи стартового меню.

---

## Примітки
- На гравця та коллайдери застосований **Physics Material з нульовим тертям**.
- Налаштування Rigidbody2D: Continuous Collision Detection, Interpolate увімкнено.
- Скрипти структуровані так, щоб розділити ввід, фізику та оновлення UI.
- ReadMe пояснює унікальну особливість (fade-in через DOTween) та реалізацію.
