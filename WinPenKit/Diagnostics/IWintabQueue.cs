namespace WinPenKit.Diagnostics;

/// <summary>
/// The Wintab packet queue of a session: how big it is, a way to enlarge it, and how often the
/// driver said it overflowed.
/// </summary>
/// <remarks>
/// <para>Wintab holds the packets it has for a context in a queue of fixed length, eight by
/// default, until the application reads them. When the application falls behind, the driver
/// drops packets and sets <c>TPS_QUEUE_ERR</c> in the status of the next one it delivers. A
/// measuring application wants the queue as large as the driver will allow, and wants to know
/// when it overflowed anyway.</para>
/// <para>Implemented by the two Wintab sessions only. The pointer backends have no queue an
/// application can size.</para>
/// </remarks>
public interface IWintabQueue
{
    /// <summary>
    /// The queue length the driver reports for the open context, in packets, or 0 when no
    /// context is open.
    /// </summary>
    int QueueSize { get; }

    /// <summary>
    /// The queue length to ask for whenever a context is opened, or 0 to leave the driver's
    /// default. Takes effect at once on an open context, and again on every reopen.
    /// </summary>
    /// <remarks>
    /// Drivers refuse sizes they cannot allocate, and a refused request leaves the context
    /// with no queue, so the session halves the request until one is accepted and falls back
    /// to the default of 8. <see cref="QueueSize"/> then says what was granted.
    /// </remarks>
    int RequestedQueueSize { get; set; }

    /// <summary>
    /// How many delivered packets carried <c>TPS_QUEUE_ERR</c>, counted before the capture
    /// region. Each is one overflow, not one lost packet.
    /// </summary>
    long QueueOverflows { get; }
}
