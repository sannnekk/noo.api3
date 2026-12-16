# TODO List

## Refactoring & removing AI slop by modules

- [ ] AssignedWorks
- [x] Auth
- [ ] Calendar
- [ ] Core
- [ ] Courses
- [ ] GoogleSheetsIntegrations
- [ ] Media
- [x] MediaDownloads
- [ ] NooTube
- [ ] Notifications
- [x] Platform
- [ ] Polls
- [ ] SavedTasks
- [ ] Sessions
- [x] Snippets
- [ ] Statistics
- [ ] Subjects
- [ ] Support
- [x] UserHistory
- [x] UserSettings
- [ ] Users
- [ ] Works

## Optimizations

- [ ] Optimize live multi-user editing
- [ ] Better load testing
- [ ] Recheck the db schema
- [ ] Better changelog generation, issue referencing

## Bugs

- [ ] Snippets:

  - [ ] Сниппеты не работают сразу же, они создаются в настройках, но в проверке использовать не могу. отправила на перепроверку, сниппеты появились, странно (Полина)
  - [ ] в сниппете есть пробел, при проверки, когда вставляешь сниппет он пропадет (хотя в настройках он стоит) (Полина)
  
- [ ] Courses:
  - [ ] не получается увидеть материалы курса
  - [ ] Не удается прикрепить ссылку в сниппет (-> не получится вставить ссылку на разбор пробника например)

- [ ] AssignedWorks:

Бесконечно переносится дедлайн проверки при нажатии (Полина)

## To implement

- [ ] More save and edit course tests
- [ ] Add shpuntik
- [ ] Change GoogleSheetsIntegrations module to TablesModule and add file download support and provider selector
- [ ] Recheck existing NOO.Platform features not implemented in this version
- [ ] Recheck versioning and add support for mobile app request versioning
- [ ] Add maintenance downtime handling
- [ ] Added mobile app statistics
- [ ] Mobile app notifications
- [ ] Recheck permissions
