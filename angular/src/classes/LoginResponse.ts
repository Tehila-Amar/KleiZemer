export class LoginResponse {
    constructor(
    public  token: string, // הטוקן JWT שקיבלת מהשרת
    public isAdmin: boolean){} // האם המשתמש הוא מנהל (true/false)
  }
  