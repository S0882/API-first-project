

const user2 = JSON.parse(sessionStorage.getItem("User"));
document.querySelector("#firstName").value = user2.firstName;
document.querySelector("#lastName").value = user2.lastName;
document.querySelector("#Email").value = user2.email;
document.querySelector("#password").value = user2.password;

//In JavaScript, variables are written in camelCase: user2 is not a clear name, use something like currentUser
//The fetch URL api/Users/ does not match the route in the API: check the case of the route, or the fetch URL, and the file name Update.js
const Update = async () => {

    const userId = user2.id;
    const userUpdate = {
        firstName: document.querySelector("#firstName").value,
        lastName: document.querySelector("#lastName").value,
        Email: document.querySelector("#Email").value,
        password: document.querySelector("#password").value,
        id: userId
    };
   
    

    try {
        const responsePut = await fetch(`api/Users/${userId}`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(userUpdate)
        });
        if (responsePut.ok) {
            sessionStorage.setItem("User", JSON.stringify(userUpdate));
            alert("The user update");
        }
        else
            throw new Error("The user is not update");
    }
    catch(e) {
        alert(e.message);
    }
}