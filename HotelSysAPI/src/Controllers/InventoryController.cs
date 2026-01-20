using HotelSysAPI.src.Models.DTOs;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelSysAPI.src.Controllers
{
    [Authorize(Roles = "Owner, Manager")]
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryRepository _inventoryRepository;

        public InventoryController(IInventoryRepository inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<InventoryDto>> GetAll()
        {
            var items = _inventoryRepository.GetAll()
                .Select(i => new InventoryDto
                {
                    Id = i.InventoryId,
                    ItemName = i.ItemName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    CreatedAt = i.CreatedAt
                })
                .ToList();

            return Ok(items);
        }

        [HttpGet("{id}")]
        public ActionResult<InventoryDto> GetById(int id)
        {
            var item = _inventoryRepository.GetById(id);
            if (item == null)
                return NotFound();

            var dto = new InventoryDto
            {
                Id = item.InventoryId,
                ItemName = item.ItemName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                CreatedAt = item.CreatedAt
            };
            return Ok(dto);
        }

        [HttpPost]
        public ActionResult<InventoryDto> Create([FromBody] InventoryDto inventoryDto)
        {
            var item = new Inventory
            {
                ItemName = inventoryDto.ItemName,
                Quantity = inventoryDto.Quantity,
                UnitPrice = inventoryDto.UnitPrice,
                CreatedAt = DateTime.UtcNow
            };

            _inventoryRepository.Add(item);
            _inventoryRepository.Save();

            // Fetch the latest item from DB and map to DTO
            var savedItem = _inventoryRepository.GetById(item.InventoryId);
            if (savedItem == null)
                return NotFound();
            var resultDto = new InventoryDto
            {
                Id = savedItem.InventoryId,
                ItemName = savedItem.ItemName,
                Quantity = savedItem.Quantity,
                UnitPrice = savedItem.UnitPrice,
                CreatedAt = savedItem.CreatedAt
            };

            // Add notification logic here if needed

            return CreatedAtAction(nameof(GetById), new { id = savedItem.InventoryId }, resultDto);
        }

        [HttpPut("{id}")]
        public ActionResult<InventoryDto> Update(int id, [FromBody] InventoryDto inventoryDto)
        {
            if (!_inventoryRepository.Exists(id))
                return NotFound();

            var item = _inventoryRepository.GetById(id);
            if (item == null)
                return NotFound();

            item.ItemName = inventoryDto.ItemName;
            item.Quantity = inventoryDto.Quantity;
            item.UnitPrice = inventoryDto.UnitPrice;
            // Do not update CreatedAt

            _inventoryRepository.Update(item);
            _inventoryRepository.Save();

            // Fetch the latest item from DB and map to DTO
            var updatedItem = _inventoryRepository.GetById(id);
            if (updatedItem == null)
                return NotFound();
            var resultDto = new InventoryDto
            {
                Id = updatedItem.InventoryId,
                ItemName = updatedItem.ItemName,
                Quantity = updatedItem.Quantity,
                UnitPrice = updatedItem.UnitPrice,
                CreatedAt = updatedItem.CreatedAt
            };

            return Ok(resultDto);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = _inventoryRepository.GetById(id);
            if (item == null)
                return NotFound();

            _inventoryRepository.Delete(item);
            _inventoryRepository.Save();

            return NoContent();
        }
    }
}