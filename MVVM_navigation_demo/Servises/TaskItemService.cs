using Microsoft.EntityFrameworkCore;
using MVVM_navigation_demo.Models;
using MVVM_navigation_demo.Servises.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_navigation_demo.Servises
{
    public class TaskItemService : ITaskItemService
    {
        //CRUD
        public async Task<List<TaskItem>> GetAllTaskItemsAsync() //список всех задач
        {
            var context = new AppContext();
            return await context.TaskItems.ToListAsync();
        }

        public async Task AddTaskItem(TaskItem t) //добавление задачи
        {
            var context = new AppContext(); //создание контектса БД
            await context.TaskItems.AddAsync(t); //асинхронно записываем в бд
            await context.SaveChangesAsync(); //обновляем изменения в бд
        }

        public async Task DeleteTaskItem(TaskItem t) //удаление задачи
        {
            var context = new AppContext();
            context.TaskItems.Remove(t);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TaskItem t)
        {
            var context = new AppContext();
            context.TaskItems.Update(t);
            await context.SaveChangesAsync();
        }
    }
}
