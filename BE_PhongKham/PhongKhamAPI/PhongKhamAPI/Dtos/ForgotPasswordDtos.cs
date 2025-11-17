namespace PhongKhamAPI.Dtos
{
    public class ForgotPasswordDtos
    {
        public class SendCodeRequest
        {
            public string Email { get; set; }
        }

        public class VerifyCodeRequest
        {
            public string Email { get; set; }
            public string Code { get; set; }
        }

        public class ResetPasswordRequest
        {
            public string Email { get; set; }
            public string NewPassword { get; set; }
        }
    }
}
