-- Создание и проверка функций базы данных

use Post_PE521;
go


-- Функция 1
-- Наибольшее количество участков у одного почтальона
-- лимит задан в одном месте: его используют функция numFreeSlots
-- и триггеры на участки
create or alter function maxDistricts() returns int
as
begin
    return 5;
end;
go


-- Функция 2
-- Количество участков, закрепленных за почтальоном
-- используется триггерами и процедурами приема и увольнения почтальона
create or alter function numDistricts(@postmanId int) returns int
as
begin
    return (
        select
            count(*)
        from
            Districts
        where
            Districts.PostmanId = @postmanId
    );
end;
go


-- Функция 3
-- Количество свободных мест для участков у работающих почтальонов,
-- кроме заданного - сколько участков можно передать при его увольнении
-- роль работника - в учетной записи, поэтому выборка из ViewEmployees
create or alter function numFreeSlots(@exceptId int) returns int
as
begin
    return (
        select
            isNull(sum(dbo.maxDistricts() - dbo.numDistricts(ViewEmployees.Id)), 0)
        from
            ViewEmployees
        where
            ViewEmployees.RoleId = 3
            and ViewEmployees.FireDate is null
            and ViewEmployees.Id <> @exceptId
    );
end;
go


-- Функция 4
-- Общая стоимость подписки по квитанции: сумма стоимостей строк подписки
-- используется при выдаче квитанции
create or alter function receiptCost(@receiptId int) returns float
as
begin
    return (
        select
            isNull(sum(Cost), 0)
        from
            ViewSubscriptions
        where
            ReceiptId = @receiptId
    );
end;
go


-- проверка функций

-- лимит участков на почтальона, ожидается 5
select dbo.maxDistricts() as MaxDistricts;
go

-- количество участков у каждого работника
-- у работников с Id 4, 5, 6 и 7: 5, 2, 2 и 1 участков соответственно;
-- у уволенного работника, заведующего и операторов участков нет
select
    Id
    , EmployeeShortName
    , RoleName
    , FireDate
    , dbo.numDistricts(Id) as TotalDistricts
from
    ViewEmployees
order by
    Id;
go

-- свободные места у остальных почтальонов
-- без работника 4: (5-2) + (5-2) + (5-1) = 10, его 5 участков передать можно
-- без работника 7: (5-5) + (5-2) + (5-2) = 6
select
    dbo.numDistricts(4)  as DistrictsOf4
    , dbo.numFreeSlots(4) as FreeSlotsWithout4
    , dbo.numDistricts(7)  as DistrictsOf7
    , dbo.numFreeSlots(7) as FreeSlotsWithout7;
go

-- стоимость квитанций
-- квитанция 1: 135 * 3 * 1 + 340 * 5 * 1 = 2105
select
    Id
    , [Number]
    , SubscriberSurname
    , dbo.receiptCost(Id) as TotalCost
from
    ViewReceipts;
go

declare @free int = dbo.numFreeSlots(4);
print char(13) + char(9) + 'Свободных мест для участков работника 4: ' + convert(nvarchar, @free) + char(13);
go
