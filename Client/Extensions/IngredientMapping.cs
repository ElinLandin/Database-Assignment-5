using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class IngredientMapping
{
    public static IngredientListDto MapTo(this Ingredient ingredient, Supplier? supplier)
    {
        return new IngredientListDto
        {
            Id = ingredient.Id,
            ArticleNumber = ingredient.ArticleNumber,
            Name = ingredient.Name,
            StockQuantityKg = ingredient.StockQuantityKg,
            PricePerKg = ingredient.PricePerKg,
            SupplierId = ingredient.SupplierId,
            Supplier = supplier is null ? "Saknas" : supplier.Name

        };
        
    }
}