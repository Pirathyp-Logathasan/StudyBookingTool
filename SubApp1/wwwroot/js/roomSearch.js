// Updates the buildings based on the Area selected by the user.

const areaSelect = document.getElementById("area");
const buildingSelect = document.getElementById("buildingId");

// Stores the Building ID from the existing reservation.
const selectedBuildingId = buildingSelect.value;

async function loadBuildings(buildingId = "") {

// Gets the selected Area
const selectedArea = areaSelect.value;
  try{
    // Fetches buildings belonging to the selected Area
    const response = await fetch(`/Room/GetBuildings?area=${encodeURIComponent(selectedArea)}`);
    if(!response.ok) throw new Error(`Server returned ${response.status}`);
    
    const buildings = await response.json();
    
    buildingSelect.innerHTML = '<option value= "">All Buildings</option>';

    // Adds the buildings returned by the controller. 
    buildings.forEach(function(building) {
      const option = document.createElement("option");
      option.value = building.id;
      option.textContent = building.name;
      buildingSelect.appendChild(option);
    });
    // Selects the requested building if it exists in the list
    buildingSelect.value = buildingId;
  }
  catch(error){
    console.error("Could not load buildings: ", error)
    buildingSelect.innerHTML = '<option value= "">Could not load buildings</option>';
  }
}

// Updates the buildings when the user changes Area
areaSelect.addEventListener("change", function() {
  loadBuildings();
});

// Loads the buildings when the Edit page opens. 
loadBuildings(selectedBuildingId)

// Show Attributes part in form only when checkmark is checked
const mainCheckbox = document.getElementById('AttributesCheckbox');
const formPart = document.getElementById('AttributesFormPart');
const subCheckboxes = formPart.querySelectorAll('input[type="checkbox"]');//All attributes in formPart

mainCheckbox.addEventListener('change', function(){
  if (this.checked){
    formPart.style.display = 'block';
  }
  else{
    formPart.style.display = 'none';
    subCheckboxes.forEach(cb => {
      cb.checked = false;//Unchecks all attribute checkboxes when you cancel needing attributes
    });
  }
});

document.addEventListener("DOMContentLoaded", () => {
  formPart.style.display = "none"; //dont show formPart on load
});

// Automatically scrolls smoothly to the room search results when the page loads,
// if the results section exists. 


document.addEventListener("DOMContentLoaded", function(){
  const result = document.getElementById("room-results");

  if(result){
    result.scrollIntoView ({behavior: "smooth"});
  }
})

