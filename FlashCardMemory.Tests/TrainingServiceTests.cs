using System;
using System.Collections.Generic;
using Domain.Entities;
using Domain.Services;
using Xunit;

//using System;
//using System.Collections.Generic;
//using FlashCardMemory;
//using Xunit;

namespace FlashCardMemory.Tests
{
    public class TrainingServiceTests
    {
        [Fact]
        public void ProcessAnswer_Correct_IncrementsBoxAndSetsNextShowTime()
        {
            // Arrange
            DateTime now = new(2025, 1, 1, 12, 0, 0, DateTimeKind.Utc);

            Card card = new()
            {
                Id = 1,
                Word = "cat",
                Definition = "кіт",
                Box = 0,
                NextShowTime = DateTime.MinValue,
                ErrorCount = 0
            };

            List<Card> cards = new() { card };
            TrainingService service = new(cards, intervalFactor: 1.0);

            // Act
            service.ProcessAnswer(card, isCorrect: true, now);

            // Assert
            Assert.Equal(1, card.Box); // 0 -> 1
            Assert.Equal(now + TimeSpan.FromSeconds(5), card.NextShowTime);
            Assert.Equal(0, card.ErrorCount);
            Assert.False(card.IsHard);
        }

        [Fact]
        public void ProcessAnswer_Wrong_SetsBoxTo1_IncrementsErrorCount_AndSetsHardIfMoreThan10()
        {
            // Arrange
            DateTime now = new(2025, 1, 1, 12, 0, 0, DateTimeKind.Utc);

            Card card = new()
            {
                Id = 1,
                Word = "dog",
                Definition = "собака",
                Box = 5,
                NextShowTime = DateTime.MinValue,
                ErrorCount = 10
            };

            List<Card> cards = new() { card };
            TrainingService service = new(cards, intervalFactor: 1.0);

            // Act
            service.ProcessAnswer(card, isCorrect: false, now);

            // Assert
            Assert.Equal(1, card.Box);
            Assert.Equal(11, card.ErrorCount);
            Assert.True(card.IsHard);
            Assert.Equal(now + TimeSpan.FromSeconds(5), card.NextShowTime);
        }

        [Fact]
        public void GetNextCard_PrefersDueCardsWithHighestBox()
        {
            // Arrange
            DateTime now = new(2025, 1, 1, 12, 0, 0, DateTimeKind.Utc);

            Card card1 = new()
            {
                Id = 1,
                Word = "cat",
                Definition = "кіт",
                Box = 2,
                NextShowTime = now.AddSeconds(-1)
            };

            Card card2 = new()
            {
                Id = 2,
                Word = "dog",
                Definition = "собака",
                Box = 5,
                NextShowTime = now.AddSeconds(-1)
            };

            Card card3 = new()
            {
                Id = 3,
                Word = "apple",
                Definition = "яблуко",
                Box = 1,
                NextShowTime = now.AddSeconds(10)
            };

            List<Card> cards = new() { card1, card2, card3 };
            TrainingService service = new(cards);

            // Act
            Card? next = service.GetNextCard(now);

            // Assert
            Assert.NotNull(next);
            Assert.Equal(2, next!.Id);
        }

        [Fact]
        public void AllCardsFinished_ReturnsTrue_WhenAllCardsAreDoneOrHard()
        {
            List<Card> cards = new()
            {
                new Card { Box = 11, IsHard = false },
                new Card { Box = 11, IsHard = false },
                new Card { Box = 5,  IsHard = true  }
            };

            TrainingService service = new(cards);

            bool result = service.AllCardsFinished();

            Assert.True(result);
        }

        [Fact]
        public void AllCardsFinished_ReturnsFalse_WhenThereIsActiveCard()
        {
            List<Card> cards = new()
            {
                new Card { Box = 11, IsHard = false },
                new Card { Box = 3,  IsHard = false }
            };

            TrainingService service = new(cards);

            bool result = service.AllCardsFinished();

            Assert.False(result);
        }
    }
}
