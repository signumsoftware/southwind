using Signum.Authorization.AuthToken;
using Signum.Authorization.AzureAD;
using Signum.Authorization.Rules;
using Signum.Files;
using Signum.Mailing;
using Signum.SMS;
using Signum.Workflow;
using Signum.Agent;

namespace Southwind.Globals;

[EntityKind(EntityKind.Main, EntityData.Master)]
public class ApplicationConfigurationEntity : Entity
{
    [StringLengthValidator(Min = 3, Max = 100)]
    public string Environment { get; set; }

    [StringLengthValidator(Min = 3, Max = 100)]
    public string DatabaseName { get; set; }

    /*Email*/
    public EmailConfigurationEmbedded Email { get; set; }

    public EmailSenderConfigurationEntity EmailSender { get; set; }

    public ChatbotConfigurationEmbedded Chatbot { get; set; }

    /*Sms*/
    public SMSConfigurationEmbedded Sms { get; set; }

    /*Auth*/
    public AuthTokenConfigurationEmbedded AuthTokens { get; set; }

    /*Workflow*/
    public WorkflowConfigurationEmbedded Workflow { get; set; }

    public FoldersConfigurationEmbedded Folders { get; set; }

    public TranslationConfigurationEmbedded Translation { get; set; }

    public AzureADConfigurationEmbedded? AzureAD { get; set; }
}


public class TranslationConfigurationEmbedded : EmbeddedEntity
{
    [Description("Azure Cognitive Service API Key")]
    [StringLengthValidator(Max = 300), FileNameValidator(allowPaths: false)]
    public string? AzureCognitiveServicesAPIKey { get; set; }

    [Description("Azure Cognitive Service Region")]
    [StringLengthValidator(Max = 300), FileNameValidator(allowPaths: false)]
    public string? AzureCognitiveServicesRegion { get; set; }

    [Description("DeepL API Key")]
    [StringLengthValidator(Max = 300), FileNameValidator(allowPaths: false)]
    public string? DeepLAPIKey { get; set; }
}


[AutoInit]
public static class ApplicationConfigurationOperation
{
    public static ExecuteSymbol<ApplicationConfigurationEntity> Save;
}

[AutoInit]
public static class SouthwindTypeCondition
{
    public static TypeConditionSymbol UserEntities;
    public static TypeConditionSymbol RoleEntities;
    public static TypeConditionSymbol CurrentEmployee;
    public static TypeConditionSymbol CurrentCustomer;
}

public class FoldersConfigurationEmbedded : EmbeddedEntity
{
    /*Predictor*/
    [StringLengthValidator(Max = 300), FileNameValidator(allowPaths: true)]
    public string PredictorModelFolder { get; set; }

    /*Dashboard*/
    [StringLengthValidator(Max = 300), FileNameValidator(allowPaths: true)]
    public string CachedQueryFolder { get; set; }

    /*Exceptions*/
    [StringLengthValidator(Max = 300), FileNameValidator(allowPaths: true)]
    public string ExceptionsFolder { get; set; }

    /*OperationLog*/
    [StringLengthValidator(Max = 300), FileNameValidator(allowPaths: true)]
    public string OperationLogFolder { get; set; }

    /*ViewLog*/
    [StringLengthValidator(Max = 300), FileNameValidator(allowPaths: true)]
    public string ViewLogFolder { get; set; }

    /*EmailMessage*/
    [StringLengthValidator(Max = 300), FileNameValidator(allowPaths: true)]
    public string EmailMessageFolder { get; set; }

    /*RestLog*/
    [StringLengthValidator(Max = 300), FileNameValidator(allowPaths: true)]
    public string RestLogFolder { get; set; }

    /*Help*/
    [StringLengthValidator(Max = 300), FileNameValidator(allowPaths: true)]
    public string HelpImagesFolder { get; set; }
}

[AutoInit]
public static class BigStringFileType
{
    public static FileTypeSymbol Exceptions;
    public static FileTypeSymbol OperationLog;
    public static FileTypeSymbol ViewLog;
    public static FileTypeSymbol EmailMessage;
    public static FileTypeSymbol RestLog;
}

[AutoInit]
public static class SouthwindAgentUseCases
{
    public static AgentSymbol MCP;
}

[AutoInit] //McpPermission
public static class SouthwindPermission
{
    public static PermissionSymbol UseMcpServer;
} //McpPermission
