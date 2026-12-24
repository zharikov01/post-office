-- Создание триггеров базы данных

use Post_PE521;
go


-- Таблица УЧАСТКИ -------------------------------------

-- добавление участков:
-- участок можно закрепить только за работающим почтальоном,
-- у почтальона не может быть больше 5 участков (функция maxDistricts)
create or alter trigger onInsertDistricts on Districts 
    for insert 
as
begin
	declare @count int;
	declare @maxDistricts int = dbo.maxDistricts();  -- лимит участков

	-- подсчет записей, закрепленных не за работающим почтальоном:
	-- работник с другой ролью, уволенный или без учетной записи
	-- (left join: работника без учетной записи нет в ViewEmployees -
	-- ViewEmployees.Id is null, такой работник тоже не почтальон)
	select 
	    @count = count(*) 
	from
	    inserted left join ViewEmployees on inserted.PostmanId = ViewEmployees.Id
	where
	    ViewEmployees.Id is null 
	    or ViewEmployees.RoleId <> 3 or ViewEmployees.FireDate is not null;

	-- откат транзакции, если есть записи, нарушающие правило
	if (@count > 0) begin
	   	raiserror('Districts: участок можно закрепить только за работающим почтальоном, зап.: %d', 16, 1, @count);
	    rollback tran; 
	end else begin
		-- подсчет записей, после которых у почтальона больше 5 участков
		-- триггер срабатывает после изменения таблицы, 
		-- поэтому новые участки уже учтены функцией
		select 
		    @count = count(*) 
		from
		    inserted
		where
		    dbo.numDistricts(inserted.PostmanId) > @maxDistricts;

		-- откат транзакции, если есть записи, нарушающие правило
		if (@count > 0) begin
		   	raiserror('Districts: у почтальона не может быть больше %d участков, зап.: %d', 16, 1, @maxDistricts, @count);
		    rollback tran; 
		end;
	end;
end;
go


-- изменение участков (передача участка другому почтальону):
-- участок можно передать только работающему почтальону,
-- у почтальона не может быть больше 5 участков (функция maxDistricts)
create or alter trigger onUpdateDistricts on Districts 
    for update 
as
begin
	declare @count int;
	declare @maxDistricts int = dbo.maxDistricts();  -- лимит участков

	-- подсчет записей, закрепленных не за работающим почтальоном:
	-- работник с другой ролью, уволенный или без учетной записи
	-- (left join: работника без учетной записи нет в ViewEmployees -
	-- ViewEmployees.Id is null, такой работник тоже не почтальон)
	select 
	    @count = count(*) 
	from
	    inserted left join ViewEmployees on inserted.PostmanId = ViewEmployees.Id
	where
	    ViewEmployees.Id is null 
	    or ViewEmployees.RoleId <> 3 or ViewEmployees.FireDate is not null;

	-- откат транзакции, если есть записи, нарушающие правило
	if (@count > 0) begin
	   	raiserror('Districts: участок можно закрепить только за работающим почтальоном, зап.: %d', 16, 1, @count);
	    rollback tran; 
	end else begin
		-- подсчет записей, после которых у почтальона больше 5 участков
		-- триггер срабатывает после изменения таблицы, 
		-- поэтому новые участки уже учтены функцией
		select 
		    @count = count(*) 
		from
		    inserted
		where
		    dbo.numDistricts(inserted.PostmanId) > @maxDistricts;

		-- откат транзакции, если есть записи, нарушающие правило
		if (@count > 0) begin
		   	raiserror('Districts: у почтальона не может быть больше %d участков, зап.: %d', 16, 1, @maxDistricts, @count);
		    rollback tran; 
		end;
	end;
end;
go

-- Таблица УЧАСТКИ -------------------------------------


-- Таблица РАБОТНИКИ -----------------------------------

-- нельзя уволить работника, пока за ним закреплены участки
create or alter trigger onUpdateEmployees on Employees 
    for update 
as
begin
	declare @count int;

	-- подсчет записей: уволен, но участки остались
	select 
	    @count = count(*) 
	from
	    inserted
	where
	    inserted.FireDate is not null
	    and dbo.numDistricts(inserted.Id) > 0;

	-- откат транзакции, если есть записи, нарушающие правило
	if (@count > 0) begin
	   	raiserror('Employees: нельзя уволить работника с участками, зап.: %d', 16, 1, @count);
	    rollback tran; 
	end;
end;
go

-- Таблица РАБОТНИКИ -----------------------------------


-- Таблица УЧЕТНЫЕ ЗАПИСИ ------------------------------

-- нельзя сменить роль почтальону, пока за ним закреплены участки:
-- роль хранится только в учетной записи, без роли 3 участки остались бы
-- за работником, который больше не почтальон
create or alter trigger onUpdateUsers on Users 
    for update 
as
begin
	declare @count int;

	-- подсчет записей: роль не "почтальон", но у работника этого человека
	-- остались участки
	select 
	    @count = count(*) 
	from
	    inserted join Employees on inserted.PersonId = Employees.PersonId
	where
	    inserted.RoleId <> 3
	    and dbo.numDistricts(Employees.Id) > 0;

	-- откат транзакции, если есть записи, нарушающие правило
	if (@count > 0) begin
	   	raiserror('Users: нельзя сменить роль почтальону с участками, зап.: %d', 16, 1, @count);
	    rollback tran; 
	end;
end;
go

-- Таблица УЧЕТНЫЕ ЗАПИСИ ------------------------------


-- Таблица ИЗДАНИЯ -------------------------------------

-- нельзя изменить цену издания: стоимость строк подписки считается 
-- по цене, новая цена изменила бы итоги уже выданных квитанций
create or alter trigger onUpdatePublications on Publications 
    for update 
as
begin
	declare @count int;

	-- подсчет записей, в которых изменена цена
	select 
	    @count = count(*) 
	from
	    inserted join deleted on inserted.Id = deleted.Id
	where
	    inserted.Price <> deleted.Price;

	-- откат транзакции, если есть записи, нарушающие правило
	if (@count > 0) begin
	   	raiserror('Publications: нельзя изменить цену издания, зап.: %d', 16, 1, @count);
	    rollback tran; 
	end;
end;
go

-- Таблица ИЗДАНИЯ -------------------------------------
