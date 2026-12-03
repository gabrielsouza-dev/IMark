namespace IMark.Shared.Models.DTO.DemoLogins;

public class DemoCompanyLoginsDTO
{
    public string CompanyTradeName { get; set; } = string.Empty;
    public DemoLoginDTO? Admin { get; set; }
    public List<DemoLoginDTO> Users { get; set; } = new();
}
