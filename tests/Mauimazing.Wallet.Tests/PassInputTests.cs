namespace Mauimazing.Wallet.Tests;

public sealed class PassInputTests
{
	[Fact]
	public void ThrowIfUnusableJwt_Null_ThrowsArgumentNullExceptionWithTheParameterName() =>
		Assert.Throws<ArgumentNullException>("jwt", () => PassInput.ThrowIfUnusableJwt(null, "jwt"));

	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData("\r\n\t")]
	public void ThrowIfUnusableJwt_EmptyOrWhiteSpace_ThrowsArgumentExceptionWithTheParameterName(string value) =>
		Assert.Throws<ArgumentException>("jwt", () => PassInput.ThrowIfUnusableJwt(value, "jwt"));

	[Theory]
	[InlineData("header.payload.signature")]
	[InlineData("not a JWT")]
	public void ThrowIfUnusableJwt_AnyOtherText_IsLeftToGoogle(string value) =>
		Assert.Null(Record.Exception(() => PassInput.ThrowIfUnusableJwt(value, "jwt")));
}
