-- Создание хранимых процедур базы данных

use Post_PE521;
go

print char(10) + '*** создание хранимых процедур ***';
go


-- Запрос 1
-- Определить наименование и количество экземпляров всех изданий,
-- получаемых отделением связи (по действующим подпискам)
-- "всех изданий" - весь каталог: left join, у издания без подписок 0
create or alter proc PublicationsCopies
as
begin
    select
        ViewPublications.PubIndex
        , ViewPublications.Title
        , ViewPublications.PublicationType
        , isNull(sum(ViewActiveSubscriptions.Copies), 0) as TotalCopies
    from
        ViewPublications left join ViewActiveSubscriptions
            on ViewPublications.Id = ViewActiveSubscriptions.PublicationId
    group by
        ViewPublications.Id
        , ViewPublications.PubIndex
        , ViewPublications.Title
        , ViewPublications.PublicationType
    order by
        TotalCopies desc, ViewPublications.Title;
end;
go


-- Запрос 2
-- По заданному адресу определить фамилию почтальона, 
-- обслуживающего подписчика
create or alter proc PostmanByAddress
    @street   nvarchar(60),  -- улица
    @building nvarchar(10)   -- номер дома
as
begin
    select
        Street
        , Building
        , DistrictNumber
        , PostmanSurname
        , PostmanName
        , PostmanPatronymic
    from
        ViewHouses
    where
        Street = @street and Building = @building;
end;
go


-- Запрос 3
-- Какие газеты выписывает гражданин с указанной фамилией, именем, отчеством?
-- паспорт и адрес выводятся, чтобы различать полных тезок
create or alter proc NewspapersBySubscriber
    @surname    nvarchar(60),  -- фамилия
    @name       nvarchar(50),  -- имя
    @patronymic nvarchar(60)   -- отчество
as
begin
    select
        SubscriberSurname
        , SubscriberName
        , SubscriberPatronymic
        , Passport
        , [Address]
        , PubIndex
        , Title
        , StartDate
        , Duration
        , Copies
    from
        ViewActiveSubscriptions
    where
        SubscriberSurname = @surname 
        and SubscriberName = @name 
        and SubscriberPatronymic = @patronymic
        and PublicationType = 'газета'
    order by
        Passport, Title;
end;
go


-- Запрос 4
-- Сколько почтальонов работает в почтовом отделении?
-- работающий почтальон - работник без даты увольнения с ролью 3 в учетной записи
create or alter proc WorkingPostmenCount
as
begin
    select
        count(*) as TotalPostmen
    from
        ViewEmployees
    where
        RoleId = 3 and FireDate is null;
end;
go


-- Запрос 5
-- На каком участке количество экземпляров подписных изданий максимально?
-- при равенстве выводятся все участки с максимальным количеством
create or alter proc DistrictWithMaxCopies
as
begin
    select
        DistrictNumber
        , PostmanShortName
        , TotalCopies
    from
        (
            select
                DistrictNumber
                , PostmanShortName
                , sum(Copies) as TotalCopies
            from
                ViewActiveSubscriptions
            group by
                DistrictId, DistrictNumber, PostmanShortName
        ) as DistrictCopies
    where
        DistrictCopies.TotalCopies = (
            select max(TotalCopies)
            from
                (
                    select sum(Copies) as TotalCopies
                    from ViewActiveSubscriptions
                    group by DistrictId, DistrictNumber, PostmanShortName
                ) as AllDistrictCopies
        )
    order by
        TotalCopies desc;
end;
go


-- Запрос 6
-- Каков средний срок подписки по каждому изданию? (по всем подпискам)
-- "по каждому изданию" - по изданиям, на которые есть подписки: обычный join
-- ("для всех" был бы left join, как в запросе 1)
-- умножение на 1.0 - чтобы получить среднее с дробной частью
create or alter proc AvgDurationByPublication
as
begin
    select
        ViewPublications.PubIndex
        , ViewPublications.Title
        , ViewPublications.PublicationType
        , round(avg(ViewSubscriptions.Duration * 1.0), 1) as AvgDuration
    from
        ViewPublications join ViewSubscriptions
            on ViewPublications.Id = ViewSubscriptions.PublicationId
    group by
        ViewPublications.Id
        , ViewPublications.PubIndex
        , ViewPublications.Title
        , ViewPublications.PublicationType
    order by
        AvgDuration desc, ViewPublications.Title;
end;
go


-- Справка
-- Количество подписчиков, количество газет и количество журналов,
-- выписанных на текущий момент подписчиками
-- "на текущий момент" - подписки, оформленные в текущем году,
-- в том числе уже закончившиеся и еще не начавшиеся
-- газеты и журналы считаются по подпискам: одна подписка - одна газета
-- или один журнал (не различные названия и не экземпляры)
create or alter proc SubscriptionsInquiry
as
begin
    declare @totalSubscribers int, @totalNewspapers int, @totalMagazines int;
    declare @year int = year(getDate());  -- текущий год

    -- подписчики, оформившие подписку в текущем году
    select @totalSubscribers = count(distinct SubscriberId) from ViewSubscriptions
    where year(IssueDate) = @year;

    -- подписки на газеты и на журналы, оформленные в текущем году
    select @totalNewspapers = count(*) from ViewSubscriptions
    where year(IssueDate) = @year and PublicationType = 'газета';
    select @totalMagazines = count(*) from ViewSubscriptions
    where year(IssueDate) = @year and PublicationType = 'журнал';

    select
        @totalSubscribers  as TotalSubscribers
        , @totalNewspapers as TotalNewspapers
        , @totalMagazines  as TotalMagazines;
end;
go


-- Отчет
-- Отчет о доставке почтой газет и журналов, упорядочен по участкам
create or alter proc DeliveryReport
as
begin
    -- итоги по отделению
    declare @totalPostmen int, @totalDistricts int, @totalPublications int;

    -- 1. по каждому участку: почтальон и перечень доставляемых изданий
    select
        DistrictNumber
        , PostmanShortName
        , PubIndex
        , Title
        , [Address]
        , Duration
        , Copies
    from
        ViewActiveSubscriptions
    order by
        DistrictNumber, Title, [Address];

    -- 2. по каждому изданию на участке: средний срок подписки 
    --    и суммарное количество экземпляров
    select
        DistrictNumber
        , PubIndex
        , Title
        , round(avg(Duration * 1.0), 1) as AvgDuration
        , sum(Copies) as TotalCopies
    from
        ViewActiveSubscriptions
    group by
        DistrictNumber
        , PublicationId
        , PubIndex
        , Title
    order by
        DistrictNumber, Title;

    -- 3. по каждому участку: количество различных подписных изданий
    --    все участки, в том числе без доставок - у них 0 изданий
    --    left join, count по столбцу правой таблицы
    --    не считает null, поэтому у участка без подписок 0
    select
        ViewDistricts.[Number] as DistrictNumber
        , ViewDistricts.PostmanShortName
        , count(distinct ViewActiveSubscriptions.PublicationId) as TotalPublications
    from
        ViewDistricts left join ViewActiveSubscriptions
            on ViewDistricts.Id = ViewActiveSubscriptions.DistrictId
    group by
        ViewDistricts.Id
        , ViewDistricts.[Number]
        , ViewDistricts.PostmanShortName
    order by
        DistrictNumber;

    -- 4. итоги по отделению: почтальоны, участки, различные издания
    select @totalPostmen = count(*) from ViewEmployees where RoleId = 3 and FireDate is null;
    select @totalDistricts = count(*) from Districts;
    select @totalPublications = count(distinct PublicationId) from ViewActiveSubscriptions;

    select 
        @totalPostmen        as TotalPostmen
        , @totalDistricts    as TotalDistricts
        , @totalPublications as TotalPublications;
end;
go


-- Процедура
-- Прием на работу почтальона заведующим
-- заведующий выбирает человека из People: новых людей заводит только оператор
-- процедура людей не добавляет;
-- если человек раньше работал в отделении - запись о работнике восстанавливается,
-- дата приема - не раньше даты прошлого увольнения
-- новому почтальону передается один участок самого загруженного почтальона,
-- если у того больше одного участка (при равенстве нагрузки - с меньшим Id)
-- роль почтальона (3) ставится в учетной записи человека: у работников ролей нет
create or alter proc HirePostman
    @personId   int,           -- человек из People
    @hireDate   date           -- дата приема на работу
as
begin
    declare @count int;             -- количество найденных записей
    declare @employeeId int;        -- новый почтальон
    declare @maxLoad int;           -- наибольшее число участков у остальных почтальонов
    declare @donorId int;           -- почтальон, который отдает участок
    declare @districtId int;        -- передаваемый участок
    declare @districtNumber int;    -- номер передаваемого участка
    declare @donorName nvarchar(80);  -- фамилия и инициалы отдающего участок
    declare @fireDate date;           -- дата прошлого увольнения, если человек работал раньше
    declare @today date = getDate();  -- сегодня

    -- для хранения кодов завершения операций
    declare @errEmployees int, @errUsers int, @errDistricts int = 0;

    -- проверки до начала транзакции
    -- человек должен быть в People: его заводит оператор
    select @count = count(*) from People where Id = @personId;
    if @count = 0 begin
        raiserror('Человек с Id %d не найден', 16, 1, @personId);
        return;
    end;

    -- у человека должна быть учетная запись: в ней хранится роль
    -- (оператор заводит человека вместе с учетной записью)
    select @count = count(*) from Users where PersonId = @personId;
    if @count = 0 begin
        raiserror('У человека с Id %d нет учетной записи', 16, 1, @personId);
        return;
    end;

    -- принять на работу можно сегодняшним или прошедшим днем
    if @hireDate is null or @hireDate > @today begin
        raiserror('Дата приема на работу не задана или позже сегодняшнего дня', 16, 1);
        return;
    end;

    -- человек уже работает в отделении (почтальоном или в другой должности)
    select @count = count(*) from Employees where PersonId = @personId and FireDate is null;
    if @count > 0 begin
        raiserror('Человек с Id %d уже работает в отделении', 16, 1, @personId);
        return;
    end;

    -- раньше работал - принять снова можно не раньше дня увольнения:
    -- иначе периоды работы пересекутся
    -- у нового работника записи нет, @fireDate остается null и проверка не срабатывает
    select @fireDate = FireDate from Employees where PersonId = @personId;
    if @hireDate < @fireDate begin
        raiserror('Дата приема на работу не может быть раньше даты прошлого увольнения', 16, 1);
        return;
    end;

    begin tran;

    -- раньше работал - восстановить запись, иначе - добавить
    select @count = count(*) from Employees where PersonId = @personId;
    if @count > 0 begin
        update Employees
        set HireDate = @hireDate, FireDate = null
        where PersonId = @personId;
        set @errEmployees = @@error;
    end else begin
        insert into Employees (PersonId, HireDate, FireDate) values
            (@personId, @hireDate, null);
        set @errEmployees = @@error;
    end;

    -- роль почтальона - в учетной записи; ставится до передачи участка:
    -- триггер на участки проверяет, что получатель - работающий почтальон
    update Users set RoleId = 3 where PersonId = @personId;
    set @errUsers = @@error;

    -- новому почтальону - один участок самого загруженного почтальона
    -- идентификатор работника найти по человеку (у человека одна запись)
    select @employeeId = Id from Employees where PersonId = @personId;

    -- наибольшая нагрузка среди остальных работающих почтальонов
    select
        @maxLoad = max(dbo.numDistricts(Id))
    from
        ViewEmployees
    where
        RoleId = 3 and FireDate is null and Id <> @employeeId;

    -- участок отдается, только если у самого загруженного их больше одного
    if @maxLoad > 1 begin
        -- самый загруженный почтальон, при равенстве - с меньшим Id
        select
            @donorId = min(Id)
        from
            ViewEmployees
        where
            RoleId = 3 and FireDate is null and Id <> @employeeId
            and dbo.numDistricts(Id) = @maxLoad;

        -- его участок с наименьшим Id передается новому почтальону
        select @districtId = min(Id) from Districts where PostmanId = @donorId;
        select @districtNumber = [Number] from Districts where Id = @districtId;
        select @donorName = EmployeeShortName from ViewEmployees where Id = @donorId;

        update Districts set PostmanId = @employeeId where Id = @districtId;
        set @errDistricts = @@error;
    end;

    -- принятие решения о судьбе транзакции
    if @errEmployees = 0 and @errUsers = 0 and @errDistricts = 0 begin
        -- участок передан или у остальных почтальонов не больше одного участка
        if @districtId is not null begin
            print 'Почтальон принят на работу, участок ' + convert(nvarchar, @districtNumber) +
                  ' передан от почтальона ' + @donorName;
        end else begin
            print 'Почтальон принят на работу без участка: у остальных почтальонов не больше одного участка';
        end;
        commit tran;
    end else begin
        print 'Прием на работу отклонен, откат транзакции';
        rollback tran;
    end;
end;
go


-- Процедура
-- Увольнение почтальона: участки уволенного передаются работающим
-- почтальонам с наименьшей нагрузкой, затем ставится дата увольнения
-- и роль учетной записи меняется на "подписчик" (4) - даже если подписок нет
-- триггеры onUpdateEmployees и onUpdateUsers
-- не позволят уволить или сменить роль, пока остались участки
-- при равенстве нагрузки участок получает почтальон с меньшим Id
create or alter proc FirePostman
    @employeeId int   -- кого увольняем
as
begin
    declare @minLoad int;  -- наименьшее число участков у остальных почтальонов
    declare @targetId int;      -- кому передаем очередной участок
    declare @districtId int;    -- очередной участок увольняемого
    declare @personId int;      -- человек: его учетная запись получает роль 4
    declare @count int;         -- количество найденных записей

    -- для хранения кодов завершения операций
    declare @errDistricts int = 0, @errEmployees int, @errUsers int;

    -- проверки до начала транзакции
    select @count = count(*) from ViewEmployees
    where Id = @employeeId and RoleId = 3 and FireDate is null;

    if @count = 0 begin
        raiserror('Работающий почтальон с Id %d не найден', 16, 1, @employeeId);
        return;
    end;

    if dbo.numFreeSlots(@employeeId) < dbo.numDistricts(@employeeId) begin
        raiserror('Участки некому передать, сначала примите нового почтальона', 16, 1);
        return;
    end;

    begin tran;

    -- передача участков по одному самому свободному почтальону
    while dbo.numDistricts(@employeeId) > 0 and @errDistricts = 0 begin
        -- наименьшая нагрузка среди остальных работающих почтальонов
        select 
            @minLoad = min(dbo.numDistricts(Id)) 
        from 
            ViewEmployees
        where 
            RoleId = 3 and FireDate is null and Id <> @employeeId;

        -- самый свободный почтальон, при равенстве - с меньшим Id
        select 
            @targetId = min(Id) 
        from 
            ViewEmployees
        where 
            RoleId = 3 and FireDate is null and Id <> @employeeId
            and dbo.numDistricts(Id) = @minLoad;

        -- очередной участок увольняемого - с наименьшим Id
        select @districtId = min(Id) from Districts where PostmanId = @employeeId;

        update Districts set PostmanId = @targetId where Id = @districtId;
        set @errDistricts = @@error;
    end;

    -- дата увольнения
    update Employees set FireDate = getDate() where Id = @employeeId;
    set @errEmployees = @@error;

    -- уволенный почтальон - подписчик: учетная запись остается, роль 4
    select @personId = PersonId from Employees where Id = @employeeId;
    update Users set RoleId = 4 where PersonId = @personId;
    set @errUsers = @@error;

    -- принятие решения о судьбе транзакции
    if @errDistricts = 0 and @errEmployees = 0 and @errUsers = 0 begin
        print 'Почтальон уволен, участки переданы, роль учетной записи - подписчик';
        commit tran;
    end else begin
        print 'Увольнение отклонено, откат транзакции';
        rollback tran;
    end;
end;
go


-- Процедура
-- Квитанция целиком: шапка и строки подписки
-- шапка: номер, дата выдачи, подписчик (фамилия и инициалы), адрес, общая стоимость
-- строки: что выписано, с какой даты, на какой срок, сколько экземпляров, стоимость
-- вызывается при оформлении подписки, добавлении издания и поиске по номеру
create or alter proc ReceiptDetails
    @receiptId int   -- квитанция
as
begin
    declare @count int;  -- количество найденных записей

    select @count = count(*) from Receipts where Id = @receiptId;
    if @count = 0 begin
        raiserror('Квитанция с Id %d не найдена', 16, 1, @receiptId);
        return;
    end;

    -- шапка квитанции
    select
        Id
        , [Number]
        , IssueDate
        , SubscriberSurname + ' ' + substring(SubscriberName, 1, 1) + '.' +
          iif(SubscriberPatronymic = '', '', substring(SubscriberPatronymic, 1, 1) + '.') as Subscriber
        , [Address]
        , dbo.receiptCost(Id) as TotalCost
    from
        ViewReceipts
    where
        Id = @receiptId;

    -- строки квитанции
    select
        PubIndex
        , Title
        , PublicationType
        , StartDate
        , Duration
        , Copies
        , Price
        , Cost
    from
        ViewSubscriptions
    where
        ReceiptId = @receiptId
    order by
        Title;
end;
go


-- Процедура
-- Поиск квитанции по номеру, выданному клиенту (например, П-2026-17),
-- и вывод квитанции целиком
create or alter proc ReceiptByNumber
    @number nvarchar(20)   -- номер квитанции
as
begin
    declare @receiptId int;  -- идентификатор найденной квитанции

    select @receiptId = Id from Receipts where [Number] = @number;

    if @receiptId is null begin
        raiserror('Квитанция %s не найдена', 16, 1, @number);
        return;
    end;

    exec ReceiptDetails @receiptId;
end;
go


-- Процедура
-- Оформление подписки зарегистрированному клиенту: квитанция с первым изданием
-- следующие издания добавляются в квитанцию процедурой AddPublicationToReceipt
-- подписка начинается с 1-го числа месяца и не раньше дня оформления
-- (задним числом нельзя), в конце выводится квитанция целиком (ReceiptDetails)
-- ошибки ввода ловят проверки до начала транзакции: квитанция не создается,
-- ее номер не пропадает; ограничения таблиц остаются страховкой
create or alter proc CreateSubscription
    @subscriberId int,        -- существующий подписчик
    @pubIndex   nvarchar(12),  -- индекс издания
    @startDate  date,          -- дата начала подписки
    @duration   int,           -- срок подписки, месяцев
    @copies     int            -- количество экземпляров
as
begin
    declare @publicationId int, @receiptId int;
    declare @count int;  -- количество найденных записей
    declare @today date = getDate();  -- день оформления, он же дата выдачи квитанции

    -- для хранения кодов завершения операций
    declare @errReceipts int, @errSubscriptions int;

    select @count = count(*) from Subscribers where Id = @subscriberId;
    if @count = 0 begin
        raiserror('Подписчик не найден', 16, 1);
        return;
    end;

    select @publicationId = Id from Publications where PubIndex = @pubIndex;
    if @publicationId is null begin
        raiserror('Издание с индексом %s не найдено', 16, 1, @pubIndex);
        return;
    end;

    if @duration < 1 or @duration > 12 begin
        raiserror('Срок подписки - от 1 до 12 месяцев', 16, 1);
        return;
    end;

    if @copies < 1 begin
        raiserror('Количество экземпляров - не меньше одного', 16, 1);
        return;
    end;

    -- задним числом подписку не оформить: начало не раньше дня оформления
    if @startDate < @today begin
        raiserror('Подписка не может начинаться раньше дня оформления', 16, 1);
        return;
    end;

    -- подписка начинается с 1-го числа: срок - полные месяцы
    if datepart(day, @startDate) <> 1 begin
        raiserror('Подписка начинается с 1-го числа месяца', 16, 1);
        return;
    end;

    begin tran;

    -- квитанция с текущей датой выдачи
    insert into Receipts (SubscriberId, IssueDate) values (@subscriberId, @today);
    set @errReceipts = @@error;
    if @errReceipts = 0 begin
        -- идентификатор квитанции, только что добавленной этой процедурой
        set @receiptId = convert(int, scope_identity());
    end;

    if @receiptId is null begin
        rollback tran;
        raiserror('Не удалось создать квитанцию', 16, 1);
        return;
    end;

    -- первая строка подписки
    insert into Subscriptions (ReceiptId, PublicationId, StartDate, Duration, Copies) values
        (@receiptId, @publicationId, @startDate, @duration, @copies);
    set @errSubscriptions = @@error;

    -- принятие решения о судьбе транзакции
    if @errSubscriptions = 0 begin
        commit tran;
        print 'Подписка оформлена';

        -- выданная квитанция целиком: шапка и строки
        exec ReceiptDetails @receiptId;
    end else begin
        rollback tran;
        raiserror('Оформление подписки отклонено, откат транзакции', 16, 1);
    end;
end;
go


-- Процедура
-- Добавление следующего издания в квитанцию, выданную сегодня:
-- выданную раньше квитанцию не изменить, ее итог уже у клиента
-- подписка начинается с 1-го числа месяца и не раньше дня оформления,
-- в конце выводится квитанция целиком (процедура ReceiptDetails)
-- одна операция insert - автоматическая транзакция, явная не нужна
create or alter proc AddPublicationToReceipt
    @receiptId  int,           -- квитанция
    @pubIndex   nvarchar(12),  -- индекс издания
    @startDate  date,          -- дата начала подписки
    @duration   int,           -- срок подписки, месяцев
    @copies     int            -- количество экземпляров
as
begin
    declare @publicationId int;
    declare @issueDate date;   -- дата выдачи квитанции
    declare @count int;        -- количество найденных записей
    declare @today date = getDate();  -- день оформления

    select @publicationId = Id from Publications where PubIndex = @pubIndex;
    select @issueDate = IssueDate from Receipts where Id = @receiptId;

    -- проверки до добавления
    if @issueDate is null begin
        raiserror('Квитанция с Id %d не найдена', 16, 1, @receiptId);
        return;
    end;

    if @issueDate <> @today begin
        raiserror('Квитанция с Id %d выдана не сегодня, оформите новую подписку', 16, 1, @receiptId);
        return;
    end;

    if @publicationId is null begin
        raiserror('Издание с индексом %s не найдено', 16, 1, @pubIndex);
        return;
    end;

    -- одно издание входит в квитанцию один раз
    select @count = count(*) from Subscriptions
    where ReceiptId = @receiptId and PublicationId = @publicationId;
    if @count > 0 begin
        raiserror('Издание с индексом %s уже есть в квитанции', 16, 1, @pubIndex);
        return;
    end;

    if @duration < 1 or @duration > 12 begin
        raiserror('Срок подписки - от 1 до 12 месяцев', 16, 1);
        return;
    end;

    if @copies < 1 begin
        raiserror('Количество экземпляров - не меньше одного', 16, 1);
        return;
    end;

    -- задним числом подписку не оформить: начало не раньше дня оформления
    if @startDate < @today begin
        raiserror('Подписка не может начинаться раньше дня оформления', 16, 1);
        return;
    end;

    -- подписка начинается с 1-го числа: срок - полные месяцы
    if datepart(day, @startDate) <> 1 begin
        raiserror('Подписка начинается с 1-го числа месяца', 16, 1);
        return;
    end;

    insert into Subscriptions (ReceiptId, PublicationId, StartDate, Duration, Copies) values
        (@receiptId, @publicationId, @startDate, @duration, @copies);

    if @@error = 0 begin
        print 'Издание добавлено в квитанцию';

        -- квитанция целиком с новой общей стоимостью
        exec ReceiptDetails @receiptId;
    end else begin
        print 'Издание не добавлено в квитанцию';
    end;
end;
go


-- Процедура
-- Добавление оператором сведений о новом подписном издании
-- вид издания задается названием (газета, журнал), индекс должен быть уникальным
-- одна операция insert - автоматическая транзакция, явная не нужна
create or alter proc AddPublication
    @pubType  nvarchar(30),  -- вид издания
    @pubIndex nvarchar(12),  -- индекс издания по каталогу
    @title    nvarchar(80),  -- название издания
    @price    float          -- подписная цена за 1 месяц за 1 экземпляр
as
begin
    declare @typeId int;  -- идентификатор вида издания
    declare @count int;   -- количество найденных записей

    -- вид издания по названию
    select @typeId = Id from PublicationTypes where [Name] = @pubType;

    -- проверки до добавления
    if @pubIndex = '' or @title = '' begin
        raiserror('Не заданы индекс или название издания', 16, 1);
        return;
    end;

    if @price <= 0 begin
        raiserror('Цена издания должна быть больше 0', 16, 1);
        return;
    end;

    if @typeId is null begin
        raiserror('Вид издания "%s" не найден', 16, 1, @pubType);
        return;
    end;

    select @count = count(*) from Publications where PubIndex = @pubIndex;
    if @count > 0 begin
        raiserror('Издание с индексом %s уже есть в каталоге', 16, 1, @pubIndex);
        return;
    end;

    insert into Publications (PublicationTypeId, PubIndex, Title, Price) values
        (@typeId, @pubIndex, @title, @price);

    if @@error = 0 begin
        print 'Издание добавлено в каталог';

        -- добавленное издание
        select
            PubIndex, Title, PublicationType, Price
        from
            ViewPublications
        where
            PubIndex = @pubIndex;
    end else begin
        print 'Издание не добавлено в каталог';
    end;
end;
go


-- Регистрация клиента без оформления подписки.
create or alter proc RegisterSubscriber
    @surname      nvarchar(60),
    @name         nvarchar(50),
    @patronymic   nvarchar(60),
    @passport     nvarchar(15),
    @login        nvarchar(50),   -- только для нового человека
    @passwordHash nvarchar(256),  -- хеш из приложения
    @street       nvarchar(60),
    @building     nvarchar(10),
    @flat         int             -- 0 - частный дом
as
begin
    declare @personId int, @houseId int, @count int;
    declare @errPeople int = 0, @errUsers int = 0, @errSubscribers int = 0;

    if isnull(@surname, '') = '' or isnull(@name, '') = '' or isnull(@passport, '') = '' begin
        raiserror('Не заданы фамилия, имя или паспорт', 16, 1);
        return;
    end;

    select
        @houseId = Houses.Id
    from
        Houses join Streets on Houses.StreetId = Streets.Id
    where
        Streets.[Name] = @street and Houses.Building = @building;

    if @houseId is null begin
        raiserror('Указанный дом не обслуживается отделением', 16, 1);
        return;
    end;

    if @flat is null or @flat < 0 begin
        raiserror('Номер квартиры не может быть отрицательным, 0 - частный дом', 16, 1);
        return;
    end;

    -- Одинаковое ФИО не означает одного человека: ключ - паспорт.
    select @personId = Id from People where Passport = @passport;
    if @personId is not null begin
        select @count = count(*) from People
        where Id = @personId and Surname = @surname
              and [Name] = @name and Patronymic = @patronymic;
        if @count = 0 begin
            raiserror('Паспорт %s принадлежит другому человеку', 16, 1, @passport);
            return;
        end;

        select @count = count(*) from Users where PersonId = @personId;
        if @count > 0 begin
            raiserror('У этого человека уже есть учетная запись', 16, 1);
            return;
        end;

        select @count = count(*) from Subscribers where PersonId = @personId;
        if @count > 0 begin
            raiserror('Этот человек уже зарегистрирован клиентом', 16, 1);
            return;
        end;

        raiserror('У существующего человека нет учетной записи', 16, 1);
        return;
    end;
    if isnull(@login, '') = '' or len(isnull(@passwordHash, '')) <> 64 begin
        raiserror('Для нового человека задайте логин и пароль учетной записи', 16, 1);
        return;
    end;

    select @count = count(*) from Users where [Login] = @login;
    if @count > 0 begin
        raiserror('Логин %s уже занят', 16, 1, @login);
        return;
    end;

    begin tran;

    insert into People (Surname, [Name], Patronymic, Passport) values
        (@surname, @name, @patronymic, @passport);
    set @errPeople = @@error;

    if @errPeople = 0 begin
        select @personId = Id from People where Passport = @passport;
        insert into Users (PersonId, [Login], PasswordHash, RoleId) values
            (@personId, @login, @passwordHash, 4);
        set @errUsers = @@error;
    end;

    if @errPeople = 0 and @errUsers = 0 begin
        insert into Subscribers (PersonId, HouseId, Flat) values
            (@personId, @houseId, @flat);
        set @errSubscribers = @@error;
    end;

    if @errPeople = 0 and @errUsers = 0 and @errSubscribers = 0 begin
        commit tran;
    end else begin
        rollback tran;
        raiserror('Не удалось зарегистрировать клиента', 16, 1);
    end;
end;
go


print char(10) + '*** завершено создание хранимых процедур ***';
go