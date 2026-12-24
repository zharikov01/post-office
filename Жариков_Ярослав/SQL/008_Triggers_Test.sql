-- Проверка триггеров базы данных
-- Выполнять на отдельной учебной БД с исходными данными из 002.
-- Для повторной проверки развернуть новую пустую учебную БД.
-- Карелин (Id 4) - 5 участков, Берестова (5) - 2, Лунёв (6) - 2,
-- Рябов (7) - 1, Ясин (8) - уволен.
use Post_PE521;
go

-- участки у работников до проверки
select Id, EmployeeShortName, RoleName, FireDate, dbo.numDistricts(Id) as TotalDistricts
from ViewEmployees order by Id;
go


-- добавление участков ------------------------------------------

-- проверочный запрос пройдет: у Берестовой 2 участка, станет 3
insert into Districts ([Number], PostmanId) values (111, 5);
go

-- проверочный запрос не пройдет: у Карелина уже 5 участков
insert into Districts ([Number], PostmanId) values (112, 4);
go

-- проверочный запрос не пройдет: Соколова - оператор, а не почтальон
insert into Districts ([Number], PostmanId) values (112, 2);
go

-- проверочный запрос не пройдет: Ясин уволен
insert into Districts ([Number], PostmanId) values (112, 8);
go

-- проверочный запрос пройдет: у Рябова 1 участок,
-- двумя записями одной операцией станет 3
insert into Districts ([Number], PostmanId) values
    (112, 7),
    (113, 7);
go

-- проверочный запрос не пройдет: у Лунёва 2 участка,
-- четыре записи одной операцией дадут 6 - отклоняется вся операция
insert into Districts ([Number], PostmanId) values
    (114, 6),
    (115, 6),
    (116, 6),
    (117, 6);
go


-- изменение участков (передача другому почтальону) -------------

-- проверочный запрос не пройдет: передать участок 106 Карелину, у него уже 5
update
    Districts
set
    PostmanId = 4
where
    [Number] = 106;
go

-- проверочный запрос пройдет: передать участок 101 от Карелина Берестовой
-- у Карелина станет 4, у Берестовой 4
update
    Districts
set
    PostmanId = 5
where
    [Number] = 101;
go

-- проверочный запрос не пройдет: передать участок уволенному Ясину
update
    Districts
set
    PostmanId = 8
where
    [Number] = 102;
go

-- проверочный запрос не пройдет: передать участок заведующему
update
    Districts
set
    PostmanId = 1
where
    [Number] = 102;
go

-- проверочный запрос не пройдет: две записи одной операцией,
-- участок 111 Лунёву допустим, участок 112 уволенному Ясину - нет,
-- отклоняется вся операция
update
    Districts
set
    PostmanId = iif([Number] = 111, 6, 8)
where
    [Number] in (111, 112);
go

-- проверочный запрос не пройдет: у Лунёва 2 участка,
-- четыре участка Карелина одной операцией дадут 6, зап.: 4
update
    Districts
set
    PostmanId = 6
where
    [Number] in (102, 103, 104, 105);
go

-- проверочный запрос пройдет: обмен участками 108 и 111 между Лунёвым
-- и Берестовой одной операцией, количество участков у них не меняется
update
    Districts
set
    PostmanId = iif(PostmanId = 5, 6, 5)
where
    [Number] in (108, 111);
go

-- участки у работников после проверки триггера
-- ожидается: Карелин 4, Берестова 4, Лунёв 2, Рябов 3
-- (участок 108 теперь у Берестовой, участок 111 - у Лунёва)
select Id, EmployeeShortName, RoleName, FireDate, dbo.numDistricts(Id) as TotalDistricts
from ViewEmployees order by Id;
go


-- изменение работников -----------------------------------------

-- проверочный запрос не пройдет: у Берестовой есть участки,
-- уволить в обход процедуры FirePostman нельзя
update
    Employees
set
    FireDate = getDate()
where
    Id = 5;
go

-- изменение учетных записей ----------------------------------

-- проверочный запрос не пройдет: у Лунёва (People 6) есть участки,
-- сменить роль его учетной записи нельзя
update
    Users
set
    RoleId = 2
where
    PersonId = 6;
go

-- проверочный запрос пройдет: у подписчицы Ясновой (People 9) участков нет,
-- роль меняется и возвращается обратно
update
    Users
set
    RoleId = 2
where
    PersonId = 9;

-- восстановить роль подписчика
update
    Users
set
    RoleId = 4
where
    PersonId = 9;
go

-- проверочный запрос пройдет: у почтальона Берестовой (People 5) меняется
-- только логин, роль остается 3
update
    Users
set
    [Login] = 'berestova_l'
where
    PersonId = 5;

-- восстановить исходный логин
update
    Users
set
    [Login] = 'berestova'
where
    PersonId = 5;
go


-- изменение работников (продолжение) ---------------------------

-- проверочный запрос пройдет: у оператора Соколова участков нет
update
    Employees
set
    HireDate = '2021-08-20'
where
    Id = 2;
go

-- у Берестовой и Лунёва дата увольнения и роль не изменились, у Ясновой - роль
-- подписчика, у Берестовой - прежний логин
select Id, EmployeeShortName, RoleName, FireDate, dbo.numDistricts(Id) as TotalDistricts
from ViewEmployees where Id in (2, 5, 6);
select PersonId, [Login], RoleName from ViewUsers where PersonId in (5, 6, 9);
go


-- изменение изданий --------------------------------------------

-- проверочный запрос не пройдет: цену издания изменить нельзя
update
    Publications
set
    Price += 100
where
    Id = 1;
go

-- проверочный запрос не пройдет: цены всех газет одной операцией, зап.: 5
update
    Publications
set
    Price += 10
where
    PublicationTypeId = 1;
go

-- проверочный запрос пройдет: название изменить можно
update
    Publications
set
    Title = 'Городской вестник (вечерний выпуск)'
where
    Id = 1;

-- восстановить исходное название
update
    Publications
set
    Title = 'Городской вестник'
where
    Id = 1;
go

-- цены и названия не изменились: у "Городского вестника" 135,
-- итог квитанции 1 по-прежнему 2105
select Id, PubIndex, Title, Price from Publications where PublicationTypeId = 1;
select dbo.receiptCost(1) as TotalCost;
go


-- увольнение, когда участки некому передать ---------------------

-- заполнить участки остальных почтальонов до предела:
-- Берестова 4 -> 5, Лунёв 2 -> 5, Рябов 3 -> 5
insert into Districts ([Number], PostmanId) values
    (114, 5),
    (115, 6), (116, 6), (117, 6),
    (118, 7), (119, 7);
go

-- проверочный запрос не пройдет: у остальных почтальонов
-- нет свободных мест для 4 участков Карелина
select dbo.numDistricts(4) as DistrictsOf4, dbo.numFreeSlots(4) as FreeSlotsWithout4;
exec FirePostman 4;
go

-- принять нового почтальона: Вьюгин (People 26, заведен оператором в 002) сразу получит участок 101 у Берестовой
-- (у Берестовой, Лунёва и Рябова по 5, при равенстве - меньший Id):
-- у Берестовой станет 4, у Вьюгина 1
exec HirePostman 26, '2026-10-01';
go

-- проверочный запрос пройдет: свободных мест 5 (у Берестовой 1, у Вьюгина 4);
-- участки 102, 103, 104 достанутся Вьюгину, участок 105 - Берестовой (у обоих стало
-- по 4, у Берестовой Id меньше); после этого триггер на работников разрешит
-- поставить дату увольнения
select dbo.numDistricts(4) as DistrictsOf4, dbo.numFreeSlots(4) as FreeSlotsWithout4;
exec FirePostman 4;
go

-- итог: Карелин уволен (роль - подписчик), участков у него нет;
-- Берестова 5, Лунёв 5, Рябов 5, Вьюгин 4
select Id, EmployeeShortName, RoleName, FireDate, dbo.numDistricts(Id) as TotalDistricts
from ViewEmployees order by Id;
go
