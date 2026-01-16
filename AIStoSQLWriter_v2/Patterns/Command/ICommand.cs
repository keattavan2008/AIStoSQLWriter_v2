namespace AIStoSQLWriter_v2.Patterns.Command
{
    /// <summary>
    /// Command pattern for UI actions
    /// </summary>
    public interface ICommand
    {
        Task ExecuteAsync();
        bool CanExecute();
    }
}
