#nullable enable

namespace Revocalize
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// Create a pending custom AI voice model
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Revocalize.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Revocalize.CreateModelResponse> CreateModelAsync(

            global::Revocalize.CreateModelRequest request,
            global::Revocalize.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a pending custom AI voice model
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Revocalize.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Revocalize.AutoSDKHttpResponse<global::Revocalize.CreateModelResponse>> CreateModelAsResponseAsync(

            global::Revocalize.CreateModelRequest request,
            global::Revocalize.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a pending custom AI voice model
        /// </summary>
        /// <param name="trainingAudioFiles">
        /// ZIP containing model.json and an audio folder.
        /// </param>
        /// <param name="trainingAudioFilesname">
        /// ZIP containing model.json and an audio folder.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Revocalize.CreateModelResponse> CreateModelAsync(
            byte[] trainingAudioFiles,
            string trainingAudioFilesname,
            global::Revocalize.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a pending custom AI voice model
        /// </summary>
        /// <param name="trainingAudioFiles">
        /// ZIP containing model.json and an audio folder.
        /// </param>
        /// <param name="trainingAudioFilesname">
        /// ZIP containing model.json and an audio folder.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Revocalize.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Revocalize.CreateModelResponse> CreateModelAsync(
            global::System.IO.Stream trainingAudioFiles,
            string trainingAudioFilesname,
            global::Revocalize.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a pending custom AI voice model
        /// </summary>
        /// <param name="trainingAudioFiles">
        /// ZIP containing model.json and an audio folder.
        /// </param>
        /// <param name="trainingAudioFilesname">
        /// ZIP containing model.json and an audio folder.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Revocalize.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Revocalize.AutoSDKHttpResponse<global::Revocalize.CreateModelResponse>> CreateModelAsResponseAsync(
            global::System.IO.Stream trainingAudioFiles,
            string trainingAudioFilesname,
            global::Revocalize.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a pending custom AI voice model
        /// </summary>
        /// <param name="trainingAudioFiles">
        /// The memory to send as the multipart 'training_audio_files' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="trainingAudioFilesname">
        /// ZIP containing model.json and an audio folder.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Revocalize.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Revocalize.CreateModelResponse> CreateModelAsync(
            global::System.ReadOnlyMemory<byte> trainingAudioFiles,
            string trainingAudioFilesname,
            global::Revocalize.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a pending custom AI voice model
        /// </summary>
        /// <param name="trainingAudioFiles">
        /// The sequence to send as the multipart 'training_audio_files' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="trainingAudioFilesname">
        /// ZIP containing model.json and an audio folder.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Revocalize.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Revocalize.CreateModelResponse> CreateModelAsync(
            global::System.Buffers.ReadOnlySequence<byte> trainingAudioFiles,
            string trainingAudioFilesname,
            global::Revocalize.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}