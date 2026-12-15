# Мастер прогулов 80-го уровня

Студент учится в университете. Каждый день у него шесть пар, а семестр длится 100 дней. Перед началом дня студент решает, на какие пары пойти, а какие прогулять.

У каждого преподавателя есть скрытое правило, по которому он спрашивает студентов. Преподаватель может спросить случайно, повторить вчерашний результат одного предмета или сравнить вчерашние результаты двух предметов. Студент узнаёт, спросили ли его, только если присутствовал на паре.

За каждый прогул и каждый съеденный за день пирожок студент получает по одному очку удовольствия. Если студент прогулял пару и преподаватель его спросил, студента отчисляют, а накопленное удовольствие обнуляется.

Цель — набрать как можно больше удовольствия за семестр и избежать отчисления.

Приложение сохраняет ход семестра в PostgreSQL. Студент общается с преподавателями по HTTP, а результаты вопросов передаются в сервис истории через очередь.


docker compose up -d --build --wait
docker compose run --rm --build student

docker compose down или 
docker compose --profile tests down

Интеграционные тесты 
docker compose run --rm --build tests --filter 'FullyQualifiedName~SkipMaster.Tests.Integration'

очистка бд интграциооных 
docker compose --profile tests stop test-db


тест
docker compose run --rm --build student

docker compose run --rm student --list

docker compose run --rm student --continue 3

docker compose run --rm --no-deps student --help

docker compose run --rm --no-deps student --once --seed 42

docker compose run --rm --build student --new