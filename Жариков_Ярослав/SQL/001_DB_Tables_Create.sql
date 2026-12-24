-- Создание базы данных "Почтовое отделение: учёт подписки и доставки"
set noexec off
go

-- Создание базы данных Post_PE521
use master
go

-- при отсутствии БД создать ее
if db_id('Post_PE521') is null
begin
	create database Post_PE521;
	print 'Создание базы данных...';
end
go

-- если БД не создана - прерывание выполнения скрипта
if db_id('Post_PE521') is null
begin
	print 'База данных Post_PE521 не создана, скрипт прерван';
	set noexec on;
end;


-- создание таблиц базы данных Post_PE521
use Post_PE521
go
print 'База данных Post_PE521 создана, переход в БД выполнен';


-- Ручная очистка только для отдельной учебной базы. Сначала удаляются представления: они созданы с schemabinding 
-- и не позволяют удалить таблицы, на которые ссылаются
/*
print char(13) + 'Удаление существующих представлений' + char(13);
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
*/

-- Затем таблицы в порядке, обратном порядку создания.
-- print char(13) + 'Удаление существующих таблиц:' + char(13);
/*
  drop table if exists Subscriptions;     -- строки подписки (что выписано по квитанции)
  drop table if exists Receipts;          -- квитанции
  drop table if exists Publications;      -- издания
  drop table if exists Subscribers;       -- подписчики
  drop table if exists Houses;            -- дома
  drop table if exists Districts;         -- участки
  drop table if exists Users;             -- учетные записи
  drop table if exists Employees;         -- работники
  drop table if exists Streets;           -- улицы
  drop table if exists PublicationTypes;  -- виды изданий
  drop table if exists People;            -- люди в любых ролях
  drop table if exists Roles;             -- роли
  */
-- если таблицы уже созданы - не менять базу
if object_id('Subscriptions')    is not null or
   object_id('Receipts')         is not null or
   object_id('Publications')     is not null or
   object_id('Subscribers')      is not null or
   object_id('Houses')           is not null or
   object_id('Districts')        is not null or
   object_id('Users')            is not null or
   object_id('Employees')        is not null or
   object_id('Streets')          is not null or
   object_id('PublicationTypes') is not null or
   object_id('People')           is not null or
   object_id('Roles')            is not null begin

   print char(13) + 'Таблицы уже существуют. Создание пропущено.' + char(13);
   set noexec on;
end;
go


-- создание таблиц базы данных

-- роли: 1 - заведующий, 2 - оператор, 3 - почтальон, 4 - подписчик
-- роль хранится только в учетной записи (Users.RoleId), у каждого пользователя
-- одна роль; у работников ролей нет
-- идентификаторы задаются явно, на них опираются триггеры и процедуры
create table Roles (
	Id      int          not null,  -- идентификатор роли, без автоинкремента
	[Name]  nvarchar(30) not null,  -- название роли

	constraint PK_Roles primary key(Id),
	constraint CK_Roles_Name unique ([Name])
);
go
print 'Post_PE521: создана таблица Roles - роли';


-- люди в любых ролях: работники, подписчики, пользователи программы
create table People (
	Id          int          not null identity(1, 1),
	Surname     nvarchar(60) not null,  -- фамилия
	[Name]      nvarchar(50) not null,  -- имя
	Patronymic  nvarchar(60) not null,  -- отчество
	Passport    nvarchar(15) not null,  -- серия и номер паспорта

	constraint PK_People primary key(Id),
	constraint CK_People_Passport unique (Passport),
	constraint CK_People_Passport_Format check (Passport like '[0-9][0-9][0-9][0-9] [0-9][0-9][0-9][0-9][0-9][0-9]')
);
go
print 'Post_PE521: создана таблица People - люди';


-- виды изданий: газета, журнал, ...
create table PublicationTypes (
	Id      int          not null identity(1, 1),
	[Name]  nvarchar(30) not null,  -- вид издания

	constraint PK_PublicationTypes primary key(Id),
	constraint CK_PublicationTypes_Name unique ([Name])
);
go
print 'Post_PE521: создана таблица PublicationTypes - виды изданий';


-- улицы
create table Streets (
	Id      int          not null identity(1, 1),
	[Name]  nvarchar(60) not null,  -- название улицы

	constraint PK_Streets primary key(Id),
	constraint CK_Streets_Name unique ([Name])
);
go
print 'Post_PE521: создана таблица Streets - улицы';


-- работники почтового отделения: прием и увольнение
-- роли у работника нет, она - в учетной записи человека (Users.RoleId):
-- работающий почтальон - работник без даты увольнения с ролью 3
-- уволить, пока есть участки, нельзя (триггер onUpdateEmployees)
create table Employees (
	Id        int   not null identity(1, 1),
	PersonId  int   not null,  -- ссылка на человека
	HireDate  date  not null,  -- дата приема на работу
	FireDate  date  null,      -- дата увольнения

	constraint PK_Employees primary key(Id),
	constraint CK_Employees_PersonId unique (PersonId),
	constraint CK_Employees_FireDate check (FireDate is null or FireDate >= HireDate),

	constraint FK_EmployeesPeople foreign key(PersonId) references People(Id)
);
go
print 'Post_PE521: создана таблица Employees - работники';


-- учетные записи для входа в программу: у каждого человека одна учетная запись
-- (оператор заводит ее вместе с человеком), у учетной записи одна роль
-- прием на работу ставит роль 3, увольнение - роль 4 (подписчик, даже без подписок);
-- сменить роль почтальону с участками нельзя (триггер onUpdateUsers)
-- пароль хешируется в приложении, в базе - только хеш
-- гость в базе не хранится, это режим работы приложения
create table Users (
	Id            int           not null identity(1, 1),
	PersonId      int           not null,  -- ссылка на человека
	[Login]       nvarchar(50)  not null,  -- логин
	PasswordHash  nvarchar(256) not null,  -- хэш пароля
	RoleId        int           not null,  -- роль: 1 - 4

	constraint PK_Users primary key(Id),
	constraint CK_Users_PersonId unique (PersonId),
	constraint CK_Users_Login unique ([Login]),

	constraint FK_UsersPeople foreign key(PersonId) references People(Id),
	constraint FK_UsersRoles  foreign key(RoleId)   references Roles(Id)
);
go
print 'Post_PE521: создана таблица Users - учетные записи';


-- участки
-- участок закрепляется только за работающим почтальоном,
-- не более 5 участков на почтальона (триггеры onInsertDistricts и onUpdateDistricts)
create table Districts (
	Id         int  not null identity(1, 1),
	[Number]   int  not null,  -- номер участка
	PostmanId  int  not null,  -- ссылка на почтальона

	constraint PK_Districts primary key(Id),
	constraint CK_Districts_Number unique ([Number]),
	constraint CK_Districts_NumberPositive check ([Number] > 0),

	constraint FK_DistrictsEmployees foreign key(PostmanId) references Employees(Id)
);
go
print 'Post_PE521: создана таблица Districts - участки';


-- дома, каждый дом относится к участку
create table Houses (
	Id          int          not null identity(1, 1),
	StreetId    int          not null,  -- ссылка на улицу
	Building    nvarchar(10) not null,  -- номер дома: 12, 12А, 5к2
	DistrictId  int          not null,  -- ссылка на участок

	constraint PK_Houses primary key(Id),

	constraint FK_HousesStreets   foreign key(StreetId)   references Streets(Id),
	constraint FK_HousesDistricts foreign key(DistrictId) references Districts(Id)
);
go

-- на одной улице не может быть двух домов с одним номером
create unique index UniqHouseAddress on Houses(StreetId, Building);
go
print 'Post_PE521: создана таблица Houses - дома';


-- подписчики
create table Subscribers (
	Id        int  not null identity(1, 1),
	PersonId  int  not null,  -- ссылка на человека
	HouseId   int  not null,  -- ссылка на дом
	Flat      int  not null,  -- номер квартиры, 0 для частного сектора

	constraint PK_Subscribers primary key(Id),
	constraint CK_Subscribers_PersonId unique (PersonId),
	constraint CK_Subscribers_Flat check (Flat >= 0),

	constraint FK_SubscribersPeople foreign key(PersonId) references People(Id),
	constraint FK_SubscribersHouses foreign key(HouseId)  references Houses(Id)
);
go
print 'Post_PE521: создана таблица Subscribers - подписчики';


-- издания, цена не редактируется (по заданию только добавление изданий):
-- изменить цену не даст триггер onUpdatePublications
create table Publications (
	Id                 int           not null identity(1, 1),
	PublicationTypeId  int           not null,  -- вид издания
	PubIndex           nvarchar(12)  not null,  -- индекс издания по каталогу
	Title              nvarchar(80)  not null,  -- название издания
	Price              float         not null,  -- подписная цена: за 1 месяц за 1 экземпляр

	constraint PK_Publications primary key(Id),
	constraint CK_Publications_PubIndex unique (PubIndex),
	constraint CK_Publications_Price check (Price > 0),

	constraint FK_PublicationsPublicationTypes foreign key(PublicationTypeId) 
	    references PublicationTypes(Id)
);
go
print 'Post_PE521: создана таблица Publications - издания';


-- квитанции
create table Receipts (
	Id            int  not null identity(1, 1),
	SubscriberId  int  not null,  -- ссылка на подписчика
	IssueDate     date not null,  -- дата выдачи квитанции

	-- номер квитанции П-<год выдачи>-<Id>, например П-2026-21
	-- вычисляемый столбец: формируется при обращении к таблице
	[Number] as ('П-' + convert(nvarchar(4), year(IssueDate)) + '-' + 
	             convert(nvarchar(10), Id)),

	constraint PK_Receipts primary key(Id),

	constraint FK_ReceiptsSubscribers foreign key(SubscriberId) references Subscribers(Id)
);
go
print 'Post_PE521: создана таблица Receipts - квитанции';


-- строки подписки: что выписано по квитанции, с какой даты и на какой срок
-- стоимость не хранится: Price * Duration * Copies
-- подписка начинается с 1-го числа месяца: срок считается полными месяцами
create table Subscriptions (
	Id             int  not null identity(1, 1),
	ReceiptId      int  not null,  -- ссылка на квитанцию
	PublicationId  int  not null,  -- ссылка на издание
	StartDate      date not null,  -- дата начала подписки
	Duration       int  not null,  -- срок подписки, месяцев
	Copies         int  not null,  -- количество экземпляров

	constraint PK_Subscriptions primary key(Id),
	constraint CK_Subscriptions_Duration check (Duration between 1 and 12),
	constraint CK_Subscriptions_Copies check (Copies > 0),
	constraint CK_Subscriptions_StartDate check (datepart(day, StartDate) = 1),

	constraint FK_SubscriptionsReceipts    foreign key(ReceiptId)     references Receipts(Id),
	constraint FK_SubscriptionsPublications foreign key(PublicationId) references Publications(Id)
);
go

-- одно издание не может дважды входить в одну квитанцию
create unique index UniqReceiptPublication on Subscriptions(ReceiptId, PublicationId);
go
print 'Post_PE521: создана таблица Subscriptions - строки подписки';


-- если не создана хотя бы одна таблица - прервать скрипт
if object_id('Roles')            is null or
   object_id('People')           is null or
   object_id('PublicationTypes') is null or
   object_id('Streets')          is null or
   object_id('Employees')        is null or
   object_id('Users')            is null or
   object_id('Districts')        is null or
   object_id('Houses')           is null or
   object_id('Subscribers')      is null or
   object_id('Publications')     is null or
   object_id('Receipts')         is null or
   object_id('Subscriptions')    is null begin

   print char(13) + 'Не все таблицы созданы' + char(13);
   set noexec on;
end;

print char(13) + 'Создание базы данных и таблиц выполнено' + char(13);
go

-- снова разрешить выполнение: после сбоя скрипт можно запустить
-- повторно в том же окне
set noexec off
go