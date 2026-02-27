using Microsoft.VisualStudio.TestTools.UnitTesting;
using StroiBlock2; // Пространство имен вашего основного проекта
using StroiBlock2.FolderMain;
using StroiBlock2.Models; // Если OrderItem находится в этом пространстве имен
using System.Collections.Generic;

// Важное замечание: В реальном проекте SaveOrder должен быть изменен,
// чтобы сделать его тестируемым (см. ниже).
// Для примера я предполагаю, что FormOrder - это класс, и SaveOrder - это его статический метод.

namespace StroiBlock2.Tests
{
    [TestClass] // Этот атрибут указывает, что класс содержит тестовые методы
    public class FormOrderTests
    {
        [TestMethod] // Этот атрибут указывает, что метод является тестовым
        public void SaveOrder_EmptyCart_ReturnsFalseAndShowsMessage()
        {
            // Arrange (Подготовка): Создаем пустую корзину
            List<OrderItem> cartItems = new List<OrderItem>();
            int orderId = -1; // Значение по умолчанию для out параметра

            // Act (Действие): Вызываем метод SaveOrder
            // Внимание: SaveOrder использует MessageBox.Show, что делает его трудно тестируемым.
            // Здесь нужен Mock, но для простоты примера мы просто вызовем его.
            // Также UserSession.IsLoggedIn нужно как-то установить для теста.
            // Без изменения SaveOrder, этот тест не будет чистым Unit-тестом.
            // Подробности ниже в "Важное замечание".

            // Если SaveOrder вызывается статически из класса FormOrder:
            // В реальном тесте, UserSession и MessageBox.Show должны быть моками.
            // Предполагаем, что для теста мы можем контролировать UserSession.
            // Например, временно устанавливаем UserSession для теста (очень плохо для Unit-тестов, но для демонстрации).
            // В идеале UserSession должен быть инжектируемой зависимостью.

            // Имитация состояния:
            // Если UserSession.IsLoggedIn статический, его трудно мокать.
            // Для целей демонстрации предположим, что он True для этого сценария.
            // Если SaveOrder вызывается из FormOrder, вам может понадобиться экземпляр FormOrder,
            // но метод статичен, так что нет.

            // Предположим, что UserSession и MessageBox мокируются или метод рефакторизирован.
            // Для целей демонстрации мы имитируем "пустая корзина"

            // Заглушка для MessageBox.Show (очень упрощенно, в реальных тестах используют фреймворки для мокирования)
            // Это невозможно сделать напрямую для статического MessageBox.Show без рефакторинга SaveOrder.
            // Поэтому этот тест покажет только результат return false.

            bool result = FormOrder.FormMyOrders(cartItems, out orderId);

            // Assert (Проверка): Проверяем ожидаемый результат
            Assert.IsFalse(result, "SaveOrder с пустой корзиной должен вернуть false.");
            Assert.AreEqual(-1, orderId, "orderId не должен быть изменен при неудачной операции.");
        }

        [TestMethod]
        public void SaveOrder_UserNotLoggedIn_ReturnsFalseAndShowsMessage()
        {
            // Arrange
            List<OrderItem> cartItems = new List<OrderItem> { new OrderItem { TotalItemPrice = 10 } };
            int orderId = -1;

            // Здесь нужно имитировать, что UserSession.IsLoggedIn == false.
            // Это также требует рефакторинга или продвинутого мокирования.
            // Для демонстрации:
            // UserSession.IsLoggedIn = false; // Это напрямую изменить нельзя, если он не статический и не публичный сеттер
            // Если SaveOrder_UserNotLoggedIn_ReturnsFalse, мы предполагаем, что внутреннее условие
            // `!UserSession.IsLoggedIn || UserSession.UserId <= 0` будет истинным.

            // Act
            bool result = FormOrder.SaveOrder(cartItems, out orderId);

            // Assert
            Assert.IsFalse(result, "SaveOrder для неавторизованного пользователя должен вернуть false.");
            Assert.AreEqual(-1, orderId, "orderId не должен быть изменен при неудачной операции.");
        }

        // ... Добавьте больше тестовых методов для различных сценариев:
        // - SaveOrder_ValidInput_ReturnsTrueAndSetsOrderId (если входные данные корректны и логин успешен)
        // - SaveOrder_DatabaseError_ReturnsFalse (если транзакция БД завершается неудачей)
        // - SaveOrder_NullCart_ReturnsFalse
    }

    // Пример OrderItem (если он определен в StroiBlock2.Models)
    public class OrderItem
    {
        public decimal TotalItemPrice { get; set; }
        // Другие свойства, если есть
    }
}
