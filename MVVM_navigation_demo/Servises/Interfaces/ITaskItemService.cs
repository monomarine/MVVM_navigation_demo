using MVVM_navigation_demo.Models;

namespace MVVM_navigation_demo.Servises.Interfaces
{
    public interface ITaskItemService
    {
        Task AddTaskItem(TaskItem t);
        Task DeleteTaskItem(TaskItem t);
        Task<List<TaskItem>> GetAllTaskItemsAsync();
        Task UpdateAsync(TaskItem t);
    }
}