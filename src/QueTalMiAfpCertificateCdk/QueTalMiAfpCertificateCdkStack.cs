using Amazon.CDK;
using Amazon.CDK.AWS.CertificateManager;
using Constructs;
using System;

namespace QueTalMiAfpCertificateCdk
{
    public class QueTalMiAfpCertificateCdkStack : Stack
    {
        internal QueTalMiAfpCertificateCdkStack(Construct scope, string id, IStackProps props = null) : base(scope, id, props)
        {
            string appName = System.Environment.GetEnvironmentVariable("APP_NAME") ?? throw new ArgumentNullException("APP_NAME");
            string region = System.Environment.GetEnvironmentVariable("REGION_AWS") ?? throw new ArgumentNullException("REGION_AWS");

            string cognitoCustomDomain = System.Environment.GetEnvironmentVariable("COGNITO_CUSTOM_DOMAIN") ?? throw new ArgumentNullException("COGNITO_CUSTOM_DOMAIN");

            // Se crea certificado para custom domain...
            Certificate certificate = new(this, $"{appName}CognitoCertificate", new CertificateProps {
                CertificateName = $"{appName}CognitoCertificate",
                DomainName = cognitoCustomDomain,
                Validation = CertificateValidation.FromDns(),
            });
        }
    }
}
