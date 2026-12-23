#nullable enable

namespace HeyGen
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Create a decision<br/>
        /// Answers typed yes/no, choice and score questions about shared text, images, videos and audio in one synchronous call. The model hears audio directly. Requires an API key with the assets:write scope; trial keys are not accepted. There is no idempotency key, so a repeated request is charged again.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HeyGen.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HeyGen.CreateDecisionResponse> CreateDecisionAsync(

            global::HeyGen.CreateDecisionRequest request,
            global::HeyGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a decision<br/>
        /// Answers typed yes/no, choice and score questions about shared text, images, videos and audio in one synchronous call. The model hears audio directly. Requires an API key with the assets:write scope; trial keys are not accepted. There is no idempotency key, so a repeated request is charged again.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::HeyGen.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::HeyGen.AutoSDKHttpResponse<global::HeyGen.CreateDecisionResponse>> CreateDecisionAsResponseAsync(

            global::HeyGen.CreateDecisionRequest request,
            global::HeyGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a decision<br/>
        /// Answers typed yes/no, choice and score questions about shared text, images, videos and audio in one synchronous call. The model hears audio directly. Requires an API key with the assets:write scope; trial keys are not accepted. There is no idempotency key, so a repeated request is charged again.
        /// </summary>
        /// <param name="model">
        /// heygen-decision-1-turbo (default) or heygen-decision-1.<br/>
        /// Example: heygen-decision-1-turbo
        /// </param>
        /// <param name="state">
        /// The material to evaluate, as a string, a JSON object or a JSON array.
        /// </param>
        /// <param name="assets">
        /// Media shared by all questions, by name.
        /// </param>
        /// <param name="questions">
        /// 1 to 400 questions by name. Each question reads the shared input again.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::HeyGen.CreateDecisionResponse> CreateDecisionAsync(
            object state,
            global::System.Collections.Generic.Dictionary<string, global::HeyGen.DecisionQuestion> questions,
            string? model = default,
            global::HeyGen.DecisionAssets? assets = default,
            global::HeyGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}