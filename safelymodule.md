# Идеи и программы для Android

## Root
• Magisk — менеджер root и подготовка загрузочного образа.
https://topjohnwu.github.io/Magisk/install.html
https://github.com/topjohnwu/Magisk/releases

• KernelSU — решение для поддерживаемых ядер Android.
https://kernelsu.org/

• APatch — проект для работы с root через ядро.
https://github.com/bmax121/APatch

Установка APK добавляет приложение. Для постоянного root следуйте документации проекта для вашей модели. Не используйте чужие патченные образы. Сохраните резервную копию данных и исходный образ вашей сборки.

## Прошивки
• LineageOS — сборки и инструкции по моделям.
https://wiki.lineageos.org/devices/
https://download.lineageos.org/

• crDroid — каталог сборок.
https://crdroid.net/downloads

Сверьте кодовое имя, ревизию, регион и требования к версии прошивки. Сравните SHA-256 с опубликованным разработчиком. Совпадение суммы не подтверждает совместимость.

## Свои файлы
Для root выберите APK менеджера и задайте имя su или абсолютный путь к нему на Android. Проверка su запускает id после подтверждения. Для обычной оболочки выберите Android shell.

На вкладке прошивок вставьте прямую HTTPS-ссылку на ZIP или выберите локальный архив. Кнопка «На телефон» копирует проверенный ZIP в Download. Установка прошивки выполняется отдельно.

## Инструменты
• Android SDK Platform-Tools — ADB и Fastboot для Windows.
https://developer.android.com/tools/releases/platform-tools

## Samsung и Knox

На Samsung появится предупреждение «УСТРОЙСТВО НЕ ДЛЯ ПРОШИВКИ». Нажмите «Понятно», чтобы продолжить. Программа не считывает состояние Knox и не блокирует вкладки. Перед изменениями сделайте резервную копию.
https://docs.samsungknox.com/admin/knox-platform-for-enterprise/faq/
