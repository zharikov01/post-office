-- Восстановление из резервной копии БД
use master;
go

-- проверка резервной копии перед восстановлением
restore verifyonly from disk='c:\Data\Backups\Post_PE521.bak'
go

restore database Post_PE521 from disk='c:\Data\Backups\Post_PE521.bak'
go

use Post_PE521;
go
