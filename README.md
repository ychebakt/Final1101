# Информационная система книжного магазина «Читай-город»

Проект разработан в рамках задания по компетенции «Программные решения для бизнеса» (репозиторий `Final1101`).

## Состав решения (`ChitaiGorodSolution.sln`)
1. **ChitaiGorod.Data** — библиотека классов доступа к данным на базе Entity Framework Core (модели сущностей, `ChitaiGorodContext` и сервисы).
2. **ChitaiGorod.Api** — веб-API (ASP.NET Core Web API) для взаимодействия клиентских приложений с БД `ChitaiGorodDB`.
3. **ChitaiGorod.Web** — веб-приложение терминала (ASP.NET Core Razor Pages) для просмотра каталога со скидками и формирования заказа.
4. **ChitaiGorod.Wpf** — настольное приложение терминала (WPF, .NET 8) с фильтрацией, поиском, сортировкой, авторизацией, оформлением заказа, печатью талона в `.txt` и управлением заказами.

## Инструкция по запуску
1. Разверните базу данных `ChitaiGorodDB` на сервере `DESKTOP-EIEDBGA\SQLEXPRESS` с помощью скрипта `db.sql`.
2. Поместите изображения книг (`1.jpg`–`20.jpg`), заглушку `picture.png` и логотип `logo.png` в папку `ChitaiGorod.Wpf/Resources/`.
3. Запустите решение `ChitaiGorodSolution.sln` в Visual Studio 2022 (настроив множественный запуск проектов: `ChitaiGorod.Api`, `ChitaiGorod.Web`, `ChitaiGorod.Wpf`).
