using Devity.NETCore.MailKit.Infrastructure.Internal;
using System;
using MailKit.Security;
using Xunit;

namespace Devity.NETCore.MailKit.Tests
{
    public class SocketOptionsTests
    {
        private static MailKitOptions Options(int port, bool security) =>
            new MailKitOptions { Server = "mail.example.com", Port = port, Security = security };

        [Theory]
        [InlineData(465, SecureSocketOptions.SslOnConnect)]
        [InlineData(587, SecureSocketOptions.StartTls)]
        [InlineData(25, SecureSocketOptions.StartTls)]
        public void Smtp_WithSecurity_NeverFallsBackToPlainText(int port, SecureSocketOptions expected) =>
            Assert.Equal(expected, MailKitProvider.SmtpSocketOptions(Options(port, security: true)));

        [Fact]
        public void Smtp_WithoutSecurity_IsPlainText() =>
            Assert.Equal(SecureSocketOptions.None, MailKitProvider.SmtpSocketOptions(Options(1025, security: false)));

        [Theory]
        [InlineData(993, SecureSocketOptions.SslOnConnect)]
        [InlineData(143, SecureSocketOptions.StartTls)]
        public void Imap_WithSecurity(int port, SecureSocketOptions expected) =>
            Assert.Equal(expected, MailKitProvider.ImapSocketOptions(Options(port, security: true)));

        [Theory]
        [InlineData(995, SecureSocketOptions.SslOnConnect)]
        [InlineData(110, SecureSocketOptions.StartTls)]
        public void Pop3_WithSecurity(int port, SecureSocketOptions expected) =>
            Assert.Equal(expected, MailKitProvider.Pop3SocketOptions(Options(port, security: true)));

        [Fact]
        public void SmtpClient_RefusesAServerWithoutStartTls()
        {
            using var server = new FakeSmtpServer(offerStartTls: false);
            using var provider = new MailKitProvider(
                new MailKitOptions { Server = "127.0.0.1", Port = server.Port, Security = true }
            );

            Assert.Throws<NotSupportedException>(() => provider.SmtpClient);
        }
    }
}
