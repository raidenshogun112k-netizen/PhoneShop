using PhoneShop.Dtos;

namespace PhoneShop.Service
{
    public interface IPayPalService
    {
        Task<string> CreatePaymentUrl(PaymentInfomation model, HttpContext context);
        Task<PaymentResponse> PaymentExecute(IQueryCollection collections);
    }
}
