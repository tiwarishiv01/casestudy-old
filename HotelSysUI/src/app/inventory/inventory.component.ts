import { Component, OnInit } from '@angular/core';
import { InventoryService, InventoryItem } from './inventory.service';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { NgFor, NgIf, DatePipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-inventory',
  standalone: true,
  imports: [ReactiveFormsModule, FormsModule, NgFor, NgIf, DatePipe, DecimalPipe],
  templateUrl: './inventory.component.html',
  styleUrls: ['./inventory.component.css']
})
export class InventoryComponent implements OnInit {
  inventory: InventoryItem[] = [];
  selectedItem: InventoryItem | null = null;
  inventoryForm: FormGroup;
  isEdit = false;
  error: string | null = null;
  loading = false;
  itemToDelete: InventoryItem | null = null;
  searchId = '';
  searchResult: InventoryItem | null = null;

  constructor(private inventoryService: InventoryService, private fb: FormBuilder) {
    this.inventoryForm = this.fb.group({
      itemName: ['', Validators.required],
      quantity: ['', [Validators.required, Validators.min(0)]],
      unitPrice: ['', [Validators.required, Validators.min(0)]]
    });
  }

  ngOnInit() {
    this.getInventory();
  }

  getInventory() {
    this.loading = true;
    this.inventoryService.getAll().subscribe({
      next: items => { this.inventory = items; this.loading = false; },
      error: err => { this.error = 'Failed to load inventory.'; this.loading = false; }
    });
  }

  selectItem(item: InventoryItem) {
    this.selectedItem = item;
    this.isEdit = true;
    this.inventoryForm.patchValue(item);
  }

  clearForm() {
    this.selectedItem = null;
    this.isEdit = false;
    this.inventoryForm.reset();
    this.error = null;
  }

  submit() {
    if (this.inventoryForm.invalid) return;
    this.loading = true;
    const itemData = this.inventoryForm.value;
    if (this.isEdit && this.selectedItem) {
      this.inventoryService.update(this.selectedItem.id, itemData).subscribe({
        next: updated => { this.getInventory(); this.clearForm(); this.loading = false; },
        error: err => { this.error = 'Update failed.'; this.loading = false; }
      });
    } else {
      this.inventoryService.add(itemData).subscribe({
        next: added => { this.getInventory(); this.clearForm(); this.loading = false; },
        error: err => { this.error = 'Add failed.'; this.loading = false; }
      });
    }
  }

  confirmDelete() {
    if (this.itemToDelete) {
      this.deleteItem(this.itemToDelete);
    }
  }

  deleteItem(item: InventoryItem) {
    this.loading = true;
    this.inventoryService.delete(item.id).subscribe({
      next: () => { this.getInventory(); this.clearForm(); this.loading = false; this.itemToDelete = null; },
      error: err => { this.error = 'Delete failed.'; this.loading = false; this.itemToDelete = null; }
    });
  }

  searchItem() {
    if (!this.searchId.trim()) return;
    this.loading = true;
    const id = Number(this.searchId.trim());
    if (isNaN(id)) { this.error = 'Invalid ID.'; this.loading = false; return; }
    this.inventoryService.getById(id).subscribe({
      next: item => { this.searchResult = item; this.loading = false; },
      error: err => { this.error = 'Item not found.'; this.searchResult = null; this.loading = false; }
    });
  }

  clearSearch() {
    this.searchId = '';
    this.searchResult = null;
    this.error = null;
  }
}
