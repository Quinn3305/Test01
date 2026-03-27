namespace TetPee.Service.Seller;

public class Request
{ public class CreateSeller: User.Request.CreateUser
    {
        public string tax_code { get; set; }
        public string company_name { get; set; }
        public string company_address { get; set; }
    }
}