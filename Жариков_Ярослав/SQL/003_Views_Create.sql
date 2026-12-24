-- Создание представлений базы данных

use Post_PE521;
go


-- удаление представлений: сначала те, что построены на других представлениях
-- create or alter здесь не подходит: представление, на которое ссылается
-- другое представление со schemabinding, изменить нельзя (ошибка 3729)
drop view if exists ViewActiveSubscriptions;
drop view if exists ViewSubscriptions;
drop view if exists ViewReceipts;
drop view if exists ViewSubscribers;
drop view if exists ViewHouses;
drop view if exists ViewDistricts;
drop view if exists ViewPublications;
drop view if exists ViewEmployees;
drop view if exists ViewUsers;
go


-- учетные записи с человеком и ролью: роль хранится только здесь,
-- у каждого человека одна учетная запись с одной ролью
create view ViewUsers with schemabinding as
select
    dbo.Users.Id
    , dbo.Users.PersonId
    , dbo.Users.RoleId

    , dbo.Users.[Login]
    , dbo.People.Surname
    , dbo.People.[Name]
    , dbo.People.Patronymic
    , dbo.People.Passport
    , dbo.Roles.[Name] as RoleName
from
    dbo.Users
        join dbo.People on dbo.Users.PersonId = dbo.People.Id
        join dbo.Roles  on dbo.Users.RoleId   = dbo.Roles.Id;
go


-- работники почтового отделения с ФИО, инициалами и ролью
-- роль - из учетной записи человека: работающий почтальон -
-- RoleId = 3 и FireDate is null
create view ViewEmployees with schemabinding as
select
    dbo.Employees.Id
    , dbo.Employees.PersonId
    , dbo.ViewUsers.RoleId

    , dbo.ViewUsers.Surname    as EmployeeSurname
    , dbo.ViewUsers.[Name]     as EmployeeName
    , dbo.ViewUsers.Patronymic as EmployeePatronymic

    -- фамилия и инициалы почтальона для отчета о доставке
    -- при пустом отчестве второй инициал не выводится
    , dbo.ViewUsers.Surname + ' ' + substring(dbo.ViewUsers.[Name], 1, 1) + '.' +
      iif(dbo.ViewUsers.Patronymic = '', '', substring(dbo.ViewUsers.Patronymic, 1, 1) + '.') as EmployeeShortName

    , dbo.ViewUsers.Passport
    , dbo.ViewUsers.RoleName
    , dbo.Employees.HireDate
    , dbo.Employees.FireDate
from
    dbo.Employees 
        join dbo.ViewUsers on dbo.Employees.PersonId = dbo.ViewUsers.PersonId;
go


-- издания с видом издания, каталог для гостя и оператора
create view ViewPublications with schemabinding as
select
    dbo.Publications.Id
    , dbo.Publications.PublicationTypeId

    , dbo.Publications.PubIndex
    , dbo.Publications.Title
    , dbo.PublicationTypes.[Name] as PublicationType
    , dbo.Publications.Price
from
    dbo.Publications 
        join dbo.PublicationTypes on dbo.Publications.PublicationTypeId = dbo.PublicationTypes.Id;
go


-- участки с почтальоном, обслуживающим участок
create view ViewDistricts with schemabinding as
select
    dbo.Districts.Id
    , dbo.Districts.PostmanId

    , dbo.Districts.[Number]
    , dbo.ViewEmployees.EmployeeSurname    as PostmanSurname
    , dbo.ViewEmployees.EmployeeName       as PostmanName
    , dbo.ViewEmployees.EmployeePatronymic as PostmanPatronymic
    , dbo.ViewEmployees.EmployeeShortName  as PostmanShortName
from
    dbo.Districts 
        join dbo.ViewEmployees on dbo.Districts.PostmanId = dbo.ViewEmployees.Id;
go


-- дома с улицей, участком и почтальоном
create view ViewHouses with schemabinding as
select
    dbo.Houses.Id
    , dbo.Houses.StreetId
    , dbo.Houses.DistrictId
    , dbo.ViewDistricts.PostmanId

    , dbo.Streets.[Name]          as Street
    , dbo.Houses.Building
    , dbo.ViewDistricts.[Number]  as DistrictNumber

    , dbo.ViewDistricts.PostmanSurname
    , dbo.ViewDistricts.PostmanName
    , dbo.ViewDistricts.PostmanPatronymic
    , dbo.ViewDistricts.PostmanShortName
from
    dbo.Houses 
        join dbo.Streets       on dbo.Houses.StreetId   = dbo.Streets.Id
        join dbo.ViewDistricts on dbo.Houses.DistrictId = dbo.ViewDistricts.Id;
go


-- подписчики с ФИО, адресом, участком и почтальоном
create view ViewSubscribers with schemabinding as
select
    dbo.Subscribers.Id
    , dbo.Subscribers.PersonId
    , dbo.Subscribers.HouseId
    , dbo.ViewHouses.DistrictId
    , dbo.ViewHouses.PostmanId

    , dbo.People.Surname    as SubscriberSurname
    , dbo.People.[Name]     as SubscriberName
    , dbo.People.Patronymic as SubscriberPatronymic
    , dbo.People.Passport

    , dbo.ViewHouses.Street
    , dbo.ViewHouses.Building
    , dbo.Subscribers.Flat

    -- адрес одной строкой: улица, номер дома и квартира
    -- для частного дома (квартира 0) квартира не выводится
    , dbo.ViewHouses.Street + ', д. ' + dbo.ViewHouses.Building +
      iif(dbo.Subscribers.Flat > 0, ', кв. ' + convert(nvarchar, dbo.Subscribers.Flat), '') as [Address]

    , dbo.ViewHouses.DistrictNumber
    , dbo.ViewHouses.PostmanSurname
    , dbo.ViewHouses.PostmanShortName
from
    dbo.Subscribers 
        join dbo.People     on dbo.Subscribers.PersonId = dbo.People.Id
        join dbo.ViewHouses on dbo.Subscribers.HouseId  = dbo.ViewHouses.Id;
go


-- квитанции с подписчиком
-- номер квитанции: П-<год выдачи>-<Id>, например П-2026-21
create view ViewReceipts with schemabinding as
select
    dbo.Receipts.Id
    , dbo.Receipts.SubscriberId
    , dbo.ViewSubscribers.DistrictId
    , dbo.ViewSubscribers.PostmanId

    , dbo.Receipts.[Number]
    , dbo.Receipts.IssueDate

    , dbo.ViewSubscribers.SubscriberSurname
    , dbo.ViewSubscribers.SubscriberName
    , dbo.ViewSubscribers.SubscriberPatronymic
    , dbo.ViewSubscribers.Passport
    , dbo.ViewSubscribers.[Address]
    , dbo.ViewSubscribers.DistrictNumber
    , dbo.ViewSubscribers.PostmanShortName
from
    dbo.Receipts 
        join dbo.ViewSubscribers on dbo.Receipts.SubscriberId = dbo.ViewSubscribers.Id;
go


-- все строки подписки: кто, что, с какой даты, на какой срок, сколько стоит
create view ViewSubscriptions with schemabinding as
select
    dbo.Subscriptions.Id
    , dbo.Subscriptions.ReceiptId
    , dbo.Subscriptions.PublicationId
    , dbo.ViewReceipts.SubscriberId
    , dbo.ViewReceipts.DistrictId
    , dbo.ViewReceipts.PostmanId

    , dbo.ViewReceipts.[Number] as ReceiptNumber
    , dbo.ViewReceipts.IssueDate

    , dbo.ViewReceipts.SubscriberSurname
    , dbo.ViewReceipts.SubscriberName
    , dbo.ViewReceipts.SubscriberPatronymic
    , dbo.ViewReceipts.Passport
    , dbo.ViewReceipts.[Address]
    , dbo.ViewReceipts.DistrictNumber
    , dbo.ViewReceipts.PostmanShortName

    , dbo.ViewPublications.PubIndex
    , dbo.ViewPublications.Title
    , dbo.ViewPublications.PublicationType
    , dbo.ViewPublications.Price

    , dbo.Subscriptions.StartDate
    , dbo.Subscriptions.Duration
    -- первый день после окончания подписки
    , dateAdd(month, dbo.Subscriptions.Duration, dbo.Subscriptions.StartDate) as EndDate
    , dbo.Subscriptions.Copies

    -- стоимость строки подписки: цена за месяц * срок * экземпляры, до копеек
    , round(dbo.ViewPublications.Price * dbo.Subscriptions.Duration * dbo.Subscriptions.Copies, 2) as Cost
from
    dbo.Subscriptions 
        join dbo.ViewReceipts     on dbo.Subscriptions.ReceiptId     = dbo.ViewReceipts.Id
        join dbo.ViewPublications on dbo.Subscriptions.PublicationId = dbo.ViewPublications.Id;
go


-- действующие на текущий момент подписки: уже начались и еще не закончились
-- EndDate - первый день после окончания, поэтому getDate() < EndDate;
-- between с последним днем подписки потерял бы этот день: getDate() содержит время
create view ViewActiveSubscriptions with schemabinding as
select
    dbo.ViewSubscriptions.Id
    , dbo.ViewSubscriptions.ReceiptId
    , dbo.ViewSubscriptions.PublicationId
    , dbo.ViewSubscriptions.SubscriberId
    , dbo.ViewSubscriptions.DistrictId
    , dbo.ViewSubscriptions.PostmanId

    , dbo.ViewSubscriptions.ReceiptNumber
    , dbo.ViewSubscriptions.IssueDate

    , dbo.ViewSubscriptions.SubscriberSurname
    , dbo.ViewSubscriptions.SubscriberName
    , dbo.ViewSubscriptions.SubscriberPatronymic
    , dbo.ViewSubscriptions.Passport
    , dbo.ViewSubscriptions.[Address]
    , dbo.ViewSubscriptions.DistrictNumber
    , dbo.ViewSubscriptions.PostmanShortName

    , dbo.ViewSubscriptions.PubIndex
    , dbo.ViewSubscriptions.Title
    , dbo.ViewSubscriptions.PublicationType
    , dbo.ViewSubscriptions.Price

    , dbo.ViewSubscriptions.StartDate
    , dbo.ViewSubscriptions.Duration
    , dbo.ViewSubscriptions.EndDate
    , dbo.ViewSubscriptions.Copies
    , dbo.ViewSubscriptions.Cost
from
    dbo.ViewSubscriptions
where
    dbo.ViewSubscriptions.StartDate <= getDate() 
    and 
    getDate() < dbo.ViewSubscriptions.EndDate;
go


-- проверка представлений
select * from ViewUsers;
select * from ViewEmployees;
select * from ViewPublications;
select * from ViewDistricts;
select * from ViewHouses;
select * from ViewSubscribers;
select * from ViewReceipts;
select * from ViewSubscriptions;
select * from ViewActiveSubscriptions;
go