using System;

namespace SCS_Shared;

// This is a base message and every other message type will inherit it
public record BaseMessage(
    string MessageType      //Defines what is the reason for communication "RegistrationRequest", "RegistrationResponse", etc.
    );



// Phase 1 - Getting TTP's Public Key
// Before doing anything, Client and Server need the TTP's public key to encrypt their IDs

// Empty request with just MessageType specified
public record TtpPublicKeyRequest(
    ) : BaseMessage("TtpPublicKeyRequest");

// Response to the TTP Key request
public record TtpPublicKeyResponse(
    string TtpPublicKey                         // String (Base64) containing TTPs public RSA key.
    ) : BaseMessage("TtpPublicKeyResponse");



// Phase 2 - Registration
// Client and Server asking for X.509 Certificate that is needed for future communication

// Request for X.509 Certificate
public record RegistrationRequest(
    string EncryptedId,                         // Your ID (encrypted with SHA-256 and with TTP's Public Key)
    string PublicKey,                           // Your Public Key (freshly generated RSA) that TTP has to add to your certificate
    string sender
    ) : BaseMessage("RegistrationRequest");

public record RegistrationResponse(
    bool IsSuccess, 
    string Certificate,                         // Your X.509 Certificate as string, you will use it to identify yourself later
    string ErrorMessage = ""                    // If IsSuccess is false then it contains the error message like "Missing ID"
    ) : BaseMessage("RegistrationResponse");



// Phase 3 - Handshake
// Client wants to get data from the server and has to ask for it

// Client asks server for access to something
public record ServiceRequest(
    string EncryptedClientId,                   // Encrypted Client's ID 
    string RequestedService                     // What does client want? "AccessToXYZ", "DataTransfer" idk whatever
    ) : BaseMessage("ServiceRequest");

// Server asks TTP if it can give access to Client that sent a ServiceRequest
public record ServerAuthRequest(
    string EncryptedServerId,                   // Encrypted Server's ID
    string ServerCertificate,                   // Servers X.509 certificate got in registration process to verify itself
    string EncryptedClientId                    // Client's ID that sent the request to the server few moments ago
    ) : BaseMessage("ServerAuthRequest");

// TTP sends a Message that the Server is Authorized
public record ServerAuthSuccess(
    string Message                              // Just a normal message
    ) : BaseMessage("ServerAuthSuccess");

// TTP asks user for more information, so that user proves himself
public record UserAuthChallenge(
    string Message                              // Some kind of message that will make client send more information
    ) : BaseMessage("UserAuthChallenge");

// Client sends information to prove itself, its the most encrypted message in the whole system.
public record UserAuthResponse(
    string EncryptedId,                         // Client's ID (encrypted)
    string EncryptedCert                        // Client's Certificate also (encrypted)
    ) : BaseMessage("UserAuthResponse");

// Phase 4 - The End
// TTP sends out generated AES-256 key to the Server and Client, from now on Client will only talk with Server.
public record SessionKeyDistribution(
    string EncryptedAesKey,                     // Session Key AES, TTP encrypts it with receiver's public key (so that only they can encrypt it)
    string AesIv,                               // Initializing Vector required for AES algorithm
    string Status                               // A message like "Handshake_Success"
    ) : BaseMessage("SessionKeyDistribution");

// Phase 5 - Client/Server communication
public record RecipesRequest(
    ) : BaseMessage("RecipesRequest");

public record RecipesResponse(
    string EncryptedRecipesList
    ) : BaseMessage("RecipesResponse");