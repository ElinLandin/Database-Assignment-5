using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.Interfaces;
using System.Collections.ObjectModel;
using Client.DTOs;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Client.Extensions;

namespace Client.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier> _supplierRepo;
    private readonly IGenericRepository<Ingredient> _ingredientRepo;
    private int _ingredientId;

    public MainViewModel(
        IGenericRepository<Supplier> supplierRepo,
        IGenericRepository<Ingredient> ingredientRepo)
    {
        _supplierRepo = supplierRepo;
        _ingredientRepo = ingredientRepo;
    }
    
    [RelayCommand]
    private async Task LoadData()
    {
        var suppliers = await _supplierRepo.ListAllAsync();
        var ingredients = await _ingredientRepo.ListAllAsync();

        Suppliers = new ObservableCollection<SupplierListDto>(
            suppliers.Select(s => s.MapTo()));

        Ingredients = new ObservableCollection<IngredientListDto>(
            ingredients.Select(i => i.MapTo(
                suppliers.FirstOrDefault(s => s.Id == i.SupplierId))));
    }

    [RelayCommand]
    private async Task AddSupplier()
    {
        if (string.IsNullOrWhiteSpace(SupplierName))
        {
            StatusMessage = "Ange leverantörens namn";
            return;
        }
        try
        {
          var supplier = new Supplier
          {
              Name = SupplierName,
              Address = SupplierAddress,
              ContactPerson = SupplierContactPerson,
              PhoneNumber = SupplierPhoneNumber,
              Email = SupplierEmail
          };  
          _supplierRepo.Add(supplier);
          await _supplierRepo.SaveAllAsync();

          await LoadData();

          StatusMessage = "Leverantören har sparats";
          SupplierName = string.Empty;
          SupplierAddress = null;
          SupplierContactPerson = null;
          SupplierPhoneNumber = null;
          SupplierEmail = null;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task DeleteSupplier(int id)
    {
        var supplier = await _supplierRepo.FindByIdAsync(id);

        if (supplier is null)
            return;

        _supplierRepo.Delete(supplier);
        await _supplierRepo.SaveAllAsync();
        await LoadData();
    }

    [RelayCommand]
    private async Task AddIngredient()
    {
        if (string.IsNullOrWhiteSpace(IngredientName) ||
            string.IsNullOrWhiteSpace(IngredientArticleNumber) ||
            SelectedSupplier is null)
        {
            StatusMessage = "Fyll i namn, artikelnummer och leverantör";
            return;
        }
        try
        {
            var ingredient = new Ingredient
            {
                ArticleNumber = IngredientArticleNumber,
                Name = IngredientName,
                PricePerKg = IngredientPrice,
                StockQuantityKg =IngredientStock,
                SupplierId = SelectedSupplier.Id
            };

            _ingredientRepo.Add(ingredient);
            await _ingredientRepo.SaveAllAsync();
            await LoadData();

            StatusMessage = "Råvaran har sparats";
            IngredientArticleNumber = "";
            IngredientName = "";
            IngredientPrice = 0;
            IngredientStock = 0;
            SelectedSupplier = null;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task EditIngredient(int id)
    {
        var ingredient = await _ingredientRepo.FindByIdAsync(id);

        if (ingredient is null)
            return;

            _ingredientId = id;
            EditIngredientName = ingredient.Name;
            EditIngredientPrice = ingredient.PricePerKg;
            EditSupplier = Suppliers.FirstOrDefault(s => s.Id == ingredient.SupplierId);
            ShowDialog = true;
    }

    [RelayCommand]
    private async Task UpdateIngredient()
    {
        try
        {
            var ingredient = await _ingredientRepo.FindByIdAsync(_ingredientId);

            if (ingredient is null || EditSupplier is null)
                return;

                ingredient.PricePerKg = EditIngredientPrice;
                ingredient.SupplierId = EditSupplier.Id;

                _ingredientRepo.Update(ingredient);
                await _ingredientRepo.SaveAllAsync();
                await LoadData();

                StatusMessage = "Råvaran har uppdaterats";
                ShowDialog = false;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        ShowDialog = false;
    }

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    [ObservableProperty]
    public partial ObservableCollection<IngredientListDto> Ingredients { get; set; } = [];

    [ObservableProperty]
    public partial string SupplierName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? SupplierAddress { get; set; }

    [ObservableProperty]
    public partial string? SupplierContactPerson { get; set; }

    [ObservableProperty]
    public partial string? SupplierEmail { get; set; }

    [ObservableProperty]
    public partial string? SupplierPhoneNumber { get; set; }

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = string.Empty;

    //------------------------------------------------------------------------------------------------

    [ObservableProperty]
    public partial string IngredientArticleNumber { get; set; } = "";

    [ObservableProperty]
    public partial string IngredientName { get; set; } = "";

    [ObservableProperty]
    public partial decimal IngredientPrice { get; set; }

    [ObservableProperty]
    public partial decimal IngredientStock { get; set; }

    [ObservableProperty]
    public partial SupplierListDto? SelectedSupplier { get; set; }

    [ObservableProperty]
    public partial string EditIngredientName { get; set; } = "";

    [ObservableProperty]
    public partial decimal EditIngredientPrice { get; set; }

    [ObservableProperty]
    public partial SupplierListDto? EditSupplier { get; set; }

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }
}
