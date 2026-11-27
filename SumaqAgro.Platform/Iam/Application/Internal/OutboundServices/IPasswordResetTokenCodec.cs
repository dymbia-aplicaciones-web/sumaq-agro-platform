namespace SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;

public interface IPasswordResetTokenCodec
{
    string Generate();
    string Hash(string token);
}
