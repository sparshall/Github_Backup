namespace PhysOps.Messages.Atrium
{
    /// <summary>
    /// update atrium when a persons badging has changed
    /// </summary>
    public class PersonChangedMessage
    {
        /// <summary>
        /// person to change
        /// </summary>
        public int WuPeopleId { get; set; }

    }
}