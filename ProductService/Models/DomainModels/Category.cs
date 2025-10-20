using SharedLib;

namespace ProductService.Models.DomainModels
{
    public class Category
    {
        public string Name { get; set; } = string.Empty;
        public CategoryPrefix Prefix { get; set; } = default!;

        public void ChangeName(string name) => Name = name;
    }
}
