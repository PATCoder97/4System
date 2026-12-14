namespace Winform4System.DataAccess.Entities.SpareParts
{
    public sealed class SparePartArea
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class SparePartAreaStock
    {
        public int MaterialId { get; set; }
        public int AreaId { get; set; }
        public int StorageId { get; set; }
        public double Quantity { get; set; }
    }
}
