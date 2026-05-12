public class VendingMachine
{
    public int MachineID { get; set; }
    public string Name { get; set; } = "";        // Название автомата
    public string SerialNumber { get; set; } = "";
    public string Model { get; set; } = "";
    public string Company { get; set; } = "";     // Компания (франчайзи)
    public string Modem { get; set; } = "";       // Модем
    public string Location { get; set; } = "";
    public string StartDate { get; set; } = "";   // Дата начала работы
    public string Status { get; set; } = "";
    public decimal FullIncome { get; set; }
}