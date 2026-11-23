# 🍕 Napoli Center

Napoli Center is a website for a made-up pizza restaurant. I built it as a school project at Nackademin to learn **Umbraco**, a CMS (Content Management System) built on .NET.

The idea is simple: the restaurant can update its menu, texts and pictures in Umbraco, and visitors get a fast, good-looking website in Swedish or English.

---

## What the website can do

- 🍕 **Show the menu** with prices, pictures and a chili rating for spicy dishes
- 📅 **Take table bookings** through a form, and save them in a database
- 🌍 **Switch between Swedish and English**
- 🔍 **Search** the whole site
- ☁️ **Show today's weather** in Stockholm on the start page
- 🗺️ **Show a map** on the contact page (only after you accept cookies)
- 🍪 **Ask before using cookies**, with a cookie policy that explains which cookies are used and why
- 📱 **Work on mobile** with its own menu for small screens

---

## How to run it

You need the **.NET 10 SDK** installed. You can download it from [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download).

**1. Download the project**
```bash
git clone https://github.com/noelbz/NapoliCenter.git
cd NapoliCenter
```

**2. Start it**
```bash
dotnet run
```

**3. Open it in your browser**
- Website: https://localhost:44317
- English version: https://localhost:44317/en
- Umbraco backoffice (where content is edited): https://localhost:44317/umbraco

All the content and pictures come with the project, so the site looks finished as soon as it starts.

> 💡 The weather shows up about 3 minutes after you start the site. That's when the background job runs for the first time.

---

## What I used

- **Umbraco 18** for the CMS
- **C# and .NET 10** for the code
- **SQLite** for the database
- **Entity Framework Core** to save bookings
- **HTML, CSS and JavaScript** for the design, with no frameworks
- **Open-Meteo** for free weather data

---

## Things I built in this project

These were the requirements for the assignment, and how I solved them:

| Requirement | How I did it |
|---|---|
| Responsive design | My own CSS, plus a hamburger menu on mobile |
| Multiple languages | Swedish and English, with a language switcher in the header |
| Search | Umbraco's built-in search (Examine) |
| Form | A table booking form that checks the input |
| Page types and blocks | Different page types, and menu items as blocks |
| Custom property | A chili picker 🌶️ I built myself for the backoffice |
| Version control | Git and GitHub |
| Use an API | Weather from the Open-Meteo API |
| Sitemap, robots.txt, 404 and cookies | All included, with my own cookie banner and a cookie policy page |
| EF Core | Bookings are saved in their own database table |
| Scheduled job | Fetches new weather every hour |
| Lighthouse score | 100/100/100/100 on desktop and 99/100/100/100 on mobile |

---

## What I learned

This was my first bigger Umbraco project. The most useful things I learned were:

- how to build page types and blocks so the content is easy to edit
- how a website can support two languages
- how to save data with Entity Framework Core
- how to ask for consent before using cookies, and explain them in a cookie policy
- how to make a website fast and accessible with the help of Lighthouse
- how to find and fix errors with the browser's developer tools

---

## Made by

**Noel Zemicael**, [github.com/noelbz](https://github.com/noelbz)
