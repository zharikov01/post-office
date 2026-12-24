namespace PostOfficeWpf.Models;

// Данные окна приема почтальона на работу: человек из People
// (людей заводит оператор, заведующий выбирает) и дата приема
// record - т.к. поля объекта не планируем менять
public record HireDatum(
    int      PersonId,                        // 0 - человек не выбран
    DateOnly HireDate                         // не позже сегодняшнего дня
);
