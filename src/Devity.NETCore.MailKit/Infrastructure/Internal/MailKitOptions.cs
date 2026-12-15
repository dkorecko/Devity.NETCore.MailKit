using System;
using System.Collections.Generic;
using System.Text;

namespace Devity.NETCore.MailKit.Infrastructure.Internal
{
    public class MailKitOptions
    {
        public MailKitOptions()
        {

        }

        /// <summary>
        /// SMTP Server address
        /// </summary>
        public string Server { get; set; }

        /// <summary>
        /// SMTP Server Port ,default is 25
        /// </summary>
        public int Port { get; set; } = 25;

        /// <summary>
        /// send user name
        /// </summary>
        public string SenderName { get; set; }

        /// <summary>
        /// send user email
        /// </summary>
        public string SenderEmail { get; set; }

        /// <summary>
        /// send user account,may be equal to senderemail
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// send user password
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Encrypt the connection: TLS from the first byte on port 465 (993 for IMAP, 995 for
        /// POP3), required STARTTLS on any other port. The server's certificate must be valid.
        /// Leave it off only for a mail catcher on this machine, such as Mailpit.
        /// </summary>
        public bool Security { get; set; } = false;
    }
}
