namespace IMark.Shared.Models.DTO.DemoLogins;

public class DemoLoginsDTO
{
    public List<DemoLoginDTO> Staff { get; set; } = new();
    public List<DemoCompanyLoginsDTO> Companies { get; set; } = new();
}
