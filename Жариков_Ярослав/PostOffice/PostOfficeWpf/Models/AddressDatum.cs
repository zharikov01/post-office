namespace PostOfficeWpf.Models;

// Данные окна запроса 2: адрес - улица и дом
// (квартира на почтальона не влияет)
// record - т.к. поля объекта не планируем менять
public record AddressDatum(
    string Street,
    string Building
);
