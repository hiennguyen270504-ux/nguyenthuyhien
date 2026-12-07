// Exercise 9.8 – Form validation
window.addEventListener('DOMContentLoaded',function(){
 var form=document.getElementById('sampleForm'); var errors=document.getElementById('errors');
 if(!form || !errors) return;
 form.addEventListener('submit',function(event){
  event.preventDefault(); var messages=[];
  var name=document.getElementById('name').value.trim();
  var phone=document.getElementById('phone').value.trim();
  var email=document.getElementById('email').value.trim();
  var pass=document.getElementById('pass').value;
  if(!name) messages.push('Name is required.');
  if(!phone) messages.push('Phone is required.');
  if(!/^\S+@\S+\.\S+$/.test(email)) messages.push('Enter a valid email address.');
  if(pass.length<6) messages.push('Password must contain at least 6 characters.');
  errors.className='visible'; errors.innerHTML=messages.length ? '<ul>'+messages.map(function(m){return '<li>'+m+'</li>';}).join('')+'</ul>' : '<p>Form submitted successfully (demo).</p>';
 });
});
