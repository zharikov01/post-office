-- Создание резервной копии БД
-- with init - копия перезаписывает файл: в нем всегда одна, последняя копия
-- (без init каждый запуск дописывает копию в конец файла, а restore 
-- без with file восстанавливает первую, самую старую)
use Post_PE521;
go

backup database Post_PE521 to disk='c:\Data\Backups\Post_PE521.bak' with init
go
