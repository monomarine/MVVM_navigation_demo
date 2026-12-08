using Moq;
using MVVM_navigation_demo.Models;
using MVVM_navigation_demo.Servises;
using MVVM_navigation_demo.Servises.Interfaces;
using MVVM_navigation_demo.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_navigation_demo.Tests
{
    public class TasksViewModel_Test
    {
        [Fact]
        public async Task SaveCommand_WhenDialogReturnsTaskItem()
        {
            // arrange
            var mockDialog = new Mock<IDialogService>();
            var mockTasItemService = new Mock<ITaskItemService>();

            TaskItem t = new TaskItem() { Title = "тестовый объект" };

            mockDialog.Setup(d => d.ShowCreateTaskDialog())
                .Returns(t);

            var vm = new TasksViewModel(
                Mock.Of<NavigationStore>(),
                mockDialog.Object,
                mockTasItemService.Object
                );

            //act
            await vm.AddTaskCommand.ExecuteAsync(null);

            //assert
            mockTasItemService.Verify(s => s.AddTaskItem(t), Times.Once);
            Assert.Contains(t, vm.Tasks);
        }


        public async Task LoadData_WhenTasksServiceReturnsThreeItems()
        {

            // arrange 
            var items = new List<TaskItem>()
            {
                new TaskItem() {Id = 1, Title = "title1", Content = "Content1"},
                new TaskItem() {Id = 2, Title = "title2", Content = "Content2"},
                new TaskItem() {Id = 3, Title = "title3", Content = "Content2"}
            };

            var mockTasksService = new Mock<ITaskItemService>();
            mockTasksService.Setup(s => s.GetAllTaskItemsAsync())
                .ReturnsAsync(items);

            var mockDialog = new Mock<IDialogService>();
            var nav = new NavigationStore();

            // act
            var vm = new TasksViewModel(nav, mockDialog.Object, mockTasksService.Object);

            await WaitForAnwer(() => vm.Tasks.Count == 3, timeout: 2000);

            //assert
            Assert.Equal(3, vm.Tasks.Count);
            Assert.Equal("title1", vm.Tasks[0].Title);
            Assert.Equal("title2", vm.Tasks[1].Title);
            Assert.Equal("title3", vm.Tasks[2].Title);

            mockTasksService.Verify(s => s.GetAllTaskItemsAsync(), Times.Once);
        }
         
        private static async Task WaitForAnwer(Func<bool> condition, int timeout = 2000)
        {
            var start = Environment.TickCount;
            while(!condition())
            {
                if (Environment.TickCount - start > timeout)
                    throw new TimeoutException("задача не выполнена в отведенное время");
                await Task.Delay(100);
            }
        }
    }
}
