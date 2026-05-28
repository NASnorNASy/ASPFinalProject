using ASPFinalProject.Models;

namespace ASPFinalProject.Services.Interfaces
{
    /// <summary>
    /// Defines business logic contracts and workflow constraints governing course registration applications, 
    /// duplicate submission filters, and student tracking status evaluation sequences.
    /// </summary>
    public interface IEnrollmentService
    {
        /// <summary>
        /// Generates a fresh, pending course enrollment request for a student after verifying single-submission business constraints.
        /// </summary>
        /// <param name="studentId">The unique tracking identifier (Guid) of the student deploying the application.</param>
        /// <param name="courseId">The unique tracking identifier (Guid) of the target educational course.</param>
        /// <returns>
        /// A tuple structure detailing execution parameters:
        /// <list type="bullet">
        ///   <item><description><c>Success</c>: Set to true if the request parameters passed duplication filters and saved cleanly; false otherwise.</description></item>
        ///   <item><description><c>Message</c>: A descriptive validation feedback string capturing error logs or success notes for user feedback blocks.</description></item>
        /// </list>
        /// </returns>
        (bool Success, string Message) SubmitRequest(Guid studentId, Guid courseId);

        /// <summary>
        /// Compiles a status tracking reference index dictionary mapping submitted application states for a specific student profile.
        /// </summary>
        /// <param name="studentId">The unique tracking identifier of the requesting student user.</param>
        /// <returns>A dictionary index mapping target <see cref="Guid"/> course keys directly to their active processing <see cref="RequestStatus"/> tokens.</returns>
        Dictionary<Guid, RequestStatus> GetStudentRequestStatuses(Guid studentId);

        /// <summary>
        /// Synchronously compiles and retrieves all enrollment applications submitted across the system database environment.
        /// </summary>
        /// <returns>A collection of full domain <see cref="EnrollmentRequest"/> records along with their preloaded relationship entity structures.</returns>
        IEnumerable<EnrollmentRequest> GetAllRequests();

        /// <summary>
        /// Updates authorization state parameters and applies review notes to a target student application entry.
        /// </summary>
        /// <param name="requestId">The unique identifier of the target registration application requiring review.</param>
        /// <param name="newStatus">The incoming processing state (Approved or Rejected) to commit to the entry record.</param>
        /// <param name="comment">The explanatory feedback text tracking reasons for approval choices or cancellation parameters.</param>
        /// <returns>True if the request record was successfully identified, edited, and saved; false if the entity index was missing.</returns>
        bool ReviewRequest(Guid requestId, RequestStatus newStatus, string comment);
    }
}