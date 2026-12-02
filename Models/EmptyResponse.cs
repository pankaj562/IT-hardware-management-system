namespace IT_Hardware_Inventory_Management_System.Models
{
    public class EmptyResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }
}
