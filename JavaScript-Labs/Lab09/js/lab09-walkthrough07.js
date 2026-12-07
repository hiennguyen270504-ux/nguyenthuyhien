// Exercise 9.7 – Working with forms
window.addEventListener('DOMContentLoaded',function(){
 var form=document.querySelector('form'); if(!form) return;
 form.addEventListener('submit',function(event){
  event.preventDefault();
  var values=[]; ['name','phone','email','pass'].forEach(function(id){var el=document.getElementById(id); if(el) values.push(id+': '+el.value);});
  alert(values.join('\n'));
 });
});
