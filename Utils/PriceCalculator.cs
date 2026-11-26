using control_work_20_11_2026.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace control_work_20_11_2026.Utils
{
    /// <summary>
    /// Статический класс для расчёта стоимости бронирования
    /// </summary>
    public static class PriceCalculator
    {
        // Коэффициенты наценок по типу номера
        private const decimal LuxSurcharge = 0.50m;
        private const decimal SuiteSurcharge = 0.80m;

        // Скидки за длительное проживание
        private const int LongStayDays = 7;
        private const int MediumStayDays = 3;
        private const decimal LongStayDiscount = 0.10m;
        private const decimal MediumStayDiscount = 0.05m;

        // Скидки по промокодам
        private const decimal Welcome10Discount = 0.10m;
        private const decimal Summer20Discount = 0.20m;
        private const decimal Vip30Discount = 0.30m;

        // Скидки по уровню лояльности
        private const decimal Loyalty1Discount = 0.05m;
        private const decimal Loyalty2Discount = 0.10m;
        private const decimal Loyalty3Discount = 0.15m;

        // Сезонные наценки
        private const decimal WinterSurcharge = 0.20m;
        private const decimal SummerSurcharge = 0.30m;

        // Налог и минимальная сумма
        private const decimal TaxRate = 0.18m;
        private const decimal MinTotal = 3000m;

        /// <summary>
        /// Рассчитать итоговую стоимость брони
        /// </summary>
        /// <param name="room">Номер</param>
        /// <param name="days">Количество дней</param>
        /// <param name="checkIn">Дата заезда (для сезонной наценки)</param>
        /// <param name="loyaltyLevel">Уровень лояльности гостя (0–3)</param>
        /// <param name="promo">Промокод (может быть null)</param>
        /// <returns>Итоговая стоимость</returns>
        public static decimal Calculate(
            Room room,
            int days,
            DateTime checkIn,
            int loyaltyLevel,
            Promo? promo)
        {
            decimal total = room.Price * days;

            total = ApplyRoomTypeSurcharge(total, room.Type);
            total = ApplyLongStayDiscount(total, days);
            total = ApplyPromoDiscount(total, promo);
            total = ApplyLoyaltyDiscount(total, loyaltyLevel);
            total = ApplySeasonSurcharge(total, checkIn.Month);
            total = ApplyTax(total);

            return Math.Max(total, MinTotal);
        }

        private static decimal ApplyRoomTypeSurcharge(decimal total, RoomType type)
        {
            return type switch
            {
                RoomType.Lux => total * (1 + LuxSurcharge),
                RoomType.Suite => total * (1 + SuiteSurcharge),
                _ => total
            };
        }

        private static decimal ApplyLongStayDiscount(decimal total, int days)
        {
            if (days >= LongStayDays)
            {
                return total * (1 - LongStayDiscount);
            }

            if (days >= MediumStayDays)
            {
                return total * (1 - MediumStayDiscount);
            }

            return total;
        }

        private static decimal ApplyPromoDiscount(decimal total, Promo? promo)
        {
            return promo switch
            {
                Promo.WELCOME10 => total * (1 - Welcome10Discount),
                Promo.SUMMER20 => total * (1 - Summer20Discount),
                Promo.VIP30 => total * (1 - Vip30Discount),
                _ => total
            };
        }

        private static decimal ApplyLoyaltyDiscount(decimal total, int level)
        {
            return level switch
            {
                1 => total * (1 - Loyalty1Discount),
                2 => total * (1 - Loyalty2Discount),
                3 => total * (1 - Loyalty3Discount),
                _ => total
            };
        }

        private static decimal ApplySeasonSurcharge(decimal total, int month)
        {
            if (month is 12 or 1 or 2)
            {
                return total * (1 + WinterSurcharge);
            }
            if (month is 6 or 7 or 8)
            {
                return total * (1 + SummerSurcharge);
            }

            return total;
        }

        private static decimal ApplyTax(decimal total)
        {
            return total * (1 + TaxRate);
        }
    }
}
