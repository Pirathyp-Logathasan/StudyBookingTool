
const roleSelect = document.getElementById("roleSelect");
const adminCodeField = document.getElementById("adminCodeField");
const adminCodeFieldInput = document.getElementById("adminCodeFieldInput");
const authenticationMessage = document.getElementById("authenticationMessage");
function updateAdminField() {

if (roleSelect.value === "Admin") {
  adminCodeField.style.display = "block";
  authenticationMessage.style.display = "block";
}
else{
  adminCodeField.style.display = "none";
  authenticationMessage.style.display = "none";
  adminCodeFieldInput.value = "";
  }
}

roleSelect.addEventListener("change", updateAdminField);
updateAdminField();

document.addEventListener("DOMContentLoaded", () => { //dont show these fields on page load
  adminCodeField.style.display = "none"; 
  authenticationMessage.style.display = "none";
});