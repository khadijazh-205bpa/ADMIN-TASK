using ADMİNtask.Models.Base;

namespace ADMİNtask.Models;

public class Slider : BaseEntity
{
    public string Title { get; set; }
    public string Category { get; set; }
    public string ImgUrl { get; set; }
}
