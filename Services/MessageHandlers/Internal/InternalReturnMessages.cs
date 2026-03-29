using System.Transactions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal;

public static class InternalReturnMessage
{
    //CGU MENU
    public const string T_CGU_MENU = $@"HXa6c76e498611f070187165bf9a4917b6";
    public const string T_CGU_MENU_BUTTON = $@"HXa0594f5e5015ec5d31cb473d7f9574bf";

    //PRINCIPAL MENU
    public const string T_PRINCIPAL_MENU = $@"HXe5c5d6565d0983beaceffbe8f43ce8fc";
    public const string T_PRINCIPAL_MENU_NAMED = $@"HX37769bf7d8c973d4659da6327bf9b017";
    public const string T_PRINCIPAL_MENU_LIGHT = $@"HX6ab3278dcc117ee4de3bf1464e09e573";
    public const string T_PRINCIPAL_MENU_LIGHT_NAMED = $@"HX122a76545ef57d53b72c03d66364b7b4";

    //PRINCIPAL MENU
    public const string T_PRINCIPAL_MENU_VISITOR = $@"HXce46c31cef5164ff71575ddc499c1532";
    public const string T_PRINCIPAL_MENU_VISITOR_LIGHT = $@"HX6230f56a8f8feda229b70dd40998e15f";

    //THANKS MENU
    public const string T_THANKS_MENU = $@"HX8a9fb34cc73636a92eee2756cdc073e4";
    public const string T_THANKS_MENU_VISITOR = $@"HXfd744945b2c3f64f698bbffda4d231ab";

    //ACCOUNT INQUIRY
    public const string ACCOUNT_INQUIRY_MENU = $@"HX579c786ac1036d91af1029af8ec85514";
    public const string ACCOUNT_CHOICE = $@"HXee0b09f1acd3398b750e1db924210ada";
    public const string ACCOUNT_MANAGER_DISPLAY = "HX86813e39fa31846dec95c80588e434ea";
    public const string ACCOUNT_RIB_DISPLAY = "HXab04c9a00f1d85d90b52c68198bc883f";
    public const string ACCOUNT_BALANCE_DISPLAY = $@"HX0ba6f71f7d9de8a8f05d0a307713c0f7";
    public const string ACCOUNT_HISTORY_DISPLAY = "HXbe705b482f74a86e7a4eb60fe545c6e2";
    public const string ACCOUNT_HISTORY_LINE = "@Date - @Type : @Description → @Amount @Currency";


    public const string ACCOUNT_NO_ACTIVE = $@"HX4b6300471a15fca9cdfd84d474498d09";

    //CLAIM
    public const string CLAIM_MENU = $@"HX9c16c54036299e3272b84afd2e0fb7dc";
    public const string CLAIM_ENTER_DETAILS = $@"HX5a81d7565d699fb8fd64c4e063d720f0";
    public const string CLAIM_SERVICE_URL = $@"HX931064d44300c703d8569e3849deef11";
    public const string CLAIM_TRACK_REQUEST = $@"HX931064d44300c703d8569e3849deef11";
    public const string CLAIM_REQUEST_DONE_THANKS = @"HX110f97298c7f3b43dfbafd3d6217ea7f";


    //CREDIT SIMULATION
    public const string CREDIT_SIMULATION_MENU = $@"HXd2b6f5664b40e9371bbb85767892ae6c";

    //Transactions
    public const string TRANSACTION_MENU = $@"HXb85a5e02b6da7b94ab3a3ab5acf5e432";
    public const string TRANSACTION_NOT_ENABLED = "HX27ff763b9efe8b26089e189b386e692d";
    public const string TRANSACTION_NO_BENEFICIARY = $"HX23131da82e64a36ba568c3aca4efa32c";
    public const string TRANSACTION_BENEFICIARY_NAME = $"HX59fc1d679ab174f8ee3a83bf3178af9f";
    public const string TRANSACTION_BENEFICIARY_ACCOUNT= $"HX47669cf9c252b2bc3262d851d08051d4";
    public const string TRANSACTION_BENEFICIARY_TEMPLATE = $@"-@Number: @Name";
    public const string TRANSACTION_BENEFICIARIES = $"HX92b48dafe9acc4362d6fed9beddd5af9";
    public const string TRANSACTION_ENTER_AMOUNT = $"HX373ee6998f51087e73c6fadabefad129";
    public const string TRANSACTION_PASSWORD = $@"HX4cf76c7ded1d29e54cd511527124bc71";
    public const string TRANSACTION_ENTER_REASON = $@"HXe44410bcae352d8e4f5b88703ea3018a";
    public const string TRANSACTION_CONFIRMATION = $@"HX06296feb9a004e853572c57206eeab05";
    public const string TRANSACTION_WALLET_CONFIRMATION = $"HXa75e9a80dd9a9fcf977cbc2bd6d25464";
    public const string TRANSACTION_REQUEST_DONE_THANKS = $@"HX091576a0ddf6ecf9236d63fad18462bd";
    public const string TRANSACTION_REQUEST_NOT_AUTHORIZED = $@"HX226ac19858dd3820e7faa5be91293151";

    //SERVICES
    public const string CARD_REQUEST_CHOICES = $@"HX20a89753e1b7278bbaaaee0114530085";
    public const string CARD_REQUEST_CONFIRMATION = $@"HXf6c405933fcdc9a07a16825087a88de6";
    public const string CARD_REQUEST_DONE_THANKS = $@"HX42c177d574278a462fd831549385b338";
    public const string BRANCHES_URL = $@"HXef92881e26615b113414acd2a8b980a3";
    public const string RDV_URL = "HX038727209ce6dd30fe108a23374dad2e";

    //Others menu
    public const string OTHER_SERVICES_MENU = $@"HX39311948ff3f9b6083556a72daaff776";

    //Account opening menu
    public const string ACCOUNT_OPENING_MENU = $@"HX9e813a3e0f522878cfe71ebddaf0306b";

    //Default no match message
    public const string DEFAULT_NO_MATCH_MESSAGE = $@"HXaeb433a263bf71f419239f8733faaee2";
    public const string DEFAULT_NO_MATCH_MESSAGE_VISITOR = $@"HX814c1ce971098858fb826db443deec3d";

    //Associer un compte
    public const string NUMBER_LINKINK_START = "HX4a1f3d66be3432d4103717dc886f354c";



    public const string PRINCIPAL_MENU_THANKS = "HX8e5883884d52fb7bbe4fa4363d1da01e";

    public const string NO_SUBSCRIPTION = $@"HX557d7d10365c2bc355f13eca403cd4b7";



    public const string ACCOUNT_INQUIRY_CHOOSE_ACCOUNT = $@"HXbe676babb80f449a4de1248e4c8826a7";

    public const string ACCOUNT_BALANCE_TEMPLATE = $@"HX3045990b386a6998616f82636205fc9e";

    public const string ACCOUNT_NO_ACTIVE_ACCOUNT = $@"HX068465989ea2d75d717893904a7fec98";

    public const string ACCOUNT_RIB_TEMPLATE = $@"HX733aadda1bdcdc2a5e6e7c531fd82185";

    public const string ACCOUNT_MANAGER_DETAILS_TEMPLATE = $@"HXd8499664c0ecdf24a1d9bc00e40d6b40";

    public const string ACCOUNT_HISTORY_TEMPLATE = $@"HXa6ba11b0a519e80ac00fffc114829588";

    public const string ACCOUNT_HISTORY_LINE_TEMPLATE = $@"@Date - @Type : @Amount @Currency - @Description";

    public const string PRINCIPAL_MENU_TRANSACTION_CHOICES = $@"HXe3480b51176d64a1a1e713d56a36cef3";


    public const string TRANSACTION_NO_OPERATOR = $"HX15603078c31d8cb316ddefdf281bb0a4";

    public const string TRANSACTION_NO_INVOICE_OPERATOR = $"HXee941ad3d2108e006467b335065d0b1c";

    public const string TRANSACTION_OPERATORS = $"HXc8791ba38ed483837f08d48208a96d1c";

    public const string TRANSACTION_INVOICE_OPERATORS = $"HX4f7cdeb5e223e9462089a3edf0dde162";

    public const string TRANSACTION_BENEFICIARIES_RETRY = $"HXa045c04981dea5986c6a257b71d184f3";

    public const string TRANSACTION_OPERATORS_RETRY = $"HX20dd837f9a105315cf85faedccad5533";

    public const string TRANSACTION_INVOICE_OPERATORS_RETRY = $"HX06101f2921b4c4f1687f104bcbaa008e";


    public const string TRANSACTION_ENTER_INVOICE_NUMBER = $"HX577ebc6f501512de71cc535b7b67eb4c";

    public const string TRANSACTION_ENTER_INVOICE_NUMBER_RETRY = $"HX861175bc5e7dc5e92c50f8cd1710e36a";

    public const string TRANSACTION_ENTER_AMOUNT_RETRY = $"HX67b3eda76c7d764cce68ab4adbfdd4d7";



    public const string TRANSACTION_INVOICE_CONFIRMATION = $"HXee7046a50b08cd3b654f7f111dcf32b8";


    public const string PRINCIPAL_MENU_SERVICE_CHOICES = $@"HXb0bf067f04e147f4a9ad2f9e93707223";

    public const string SERVICE_REQUEST_DONE_THANKS = "HX2dd78950180805d232229fc1f7fa4b6b";

    public static string SERVICE_REQUEST_TRACKING = $@"HX9d030ecc6388e73ed09b7c6d07d0ad1a";

    public static string SERVICE_TRACKING_RESPONSE = $@"HXfd4a3ee76a4b216c925c91d4240a9890";

    public static string SERVICE_INQUIRY_CHEQUE_MENU = $@"HX54eb080492b4b923e2416ef8b5ce1df9";

    public static string SERVICE_CARD_REQUEST_CONFIRMATION = @"HX68ee74822e201b6d1c279d8bdd19ac65";

    public static string SERVICE_CHEQUE_REQUEST_CONFIRMATION = @"HX98190404945a0125d3f5cdf4fdef6e56";

    public const string SERVICE_CARD_BLOCK_CONFIRMATION = $@"HX234e28e52644ef746559f92ecd613e5d";

    public const string SERVICE_CARD_UNBLOCK_CONFIRMATION = $@"HXef92044038a25d5e56a12d28c202e6c9";

    public const string SERVICE_CARD_BLOCK_ACCEPTED = $@"HXa334e6363031c47e31e410ac10dd6c77";

    public const string SERVICE_CARD_UNBLOCK_ACCEPTED = $@"HXfe891b644e9eeadb6e4f1c772b8ff56c";

    public const string SERVICE_CONTACT_UPDATE_URL = $@"HX9323a57a7640139c79d560aa16c36518";

    public const string SERVICE_LOAN_SIMULATOR_URL = $@"HX58d54dcb3377112582f0bee68cc1f6dd";

    public const string SERVICE_MEETING_REQUEST_URL = $@"HXfc98bc5a7e0617f8830ae209c815f112";

    public const string SERVICE_SKIP_LINE_BRANCHES_CHOICES = $@"HXc9aaa3b92ffcec685e330b9a5707736e";

    public const string SERVICE_SKIP_LINE_ACCEPTED = $@"HX527d805804bbf584b5d10648194c44bf";

    public const string PRINCIPAL_MENU_CLAIM_CHOICES = $@"HX3999c2879d69310a19e2b82de55cc779";

    public const string PRINCIPAL_MENU_BRANCH_CHOICES = $@"HX37dd3cfc2ec8d13713bd118a2261aabd";

    public const string BRANCH_LOCALIZATION_TEMPLATE = $@"HX71b1a07be3442b65526445a8522c457e";

    public const string GAB_LOCALIZATION_TEMPLATE = $@"HX33efa3a13dcd00dce7e7fd736a0760fc";

    public const string ERROR_MESSAGE = $@"HX43473f90167dd281bc299f0a22fb4fcc";
}